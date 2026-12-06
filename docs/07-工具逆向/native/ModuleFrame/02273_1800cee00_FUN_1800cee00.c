
void FUN_1800cee00(undefined8 param_1,LPCSTR param_2,int param_3)

{
  char cVar1;
  DWORD DVar2;
  BOOL BVar3;
  HANDLE hFileMappingObject;
  undefined8 uVar4;
  LPVOID pvVar5;
  LPVOID lpBaseAddress;
  char *pcVar6;
  undefined8 in_stack_ffffffffffffffb8;
  undefined4 uVar8;
  undefined8 uVar7;
  undefined8 in_stack_ffffffffffffffd0;
  undefined4 uVar10;
  undefined8 uVar9;
  
  uVar10 = (undefined4)((ulonglong)in_stack_ffffffffffffffd0 >> 0x20);
  uVar8 = (undefined4)((ulonglong)in_stack_ffffffffffffffb8 >> 0x20);
  if ((param_2 == (LPCSTR)0x0) || (param_3 == 0)) {
    cVar1 = FUN_18001dbc0(4);
    if (cVar1 == '\0') {
      return;
    }
    uVar4 = FUN_18001db50();
    FUN_180015b40(uVar4,4,"[%s@%d] param error, pSharedMemName=%llp, nExecuteCount=%d",
                  "CModuleRstCache::WriteExecuteCountInSharedMemory",CONCAT44(uVar8,0x634),param_2,
                  param_3);
    return;
  }
  hFileMappingObject = OpenFileMappingA(0xf001f,0,param_2);
  DVar2 = GetLastError();
  if (hFileMappingObject == (HANDLE)0x0) {
    cVar1 = FUN_18001dbc0(4);
    if (cVar1 == '\0') {
      return;
    }
    uVar4 = FUN_18001db50();
    FUN_180015b40(uVar4,4,"[%s@%d] OpenMapping fail, name %s, error %x",
                  "CModuleRstCache::WriteExecuteCountInSharedMemory",CONCAT44(uVar8,0x63d),param_2,
                  DVar2);
    return;
  }
  pvVar5 = (LPVOID)FUN_1800cf160(param_1);
  uVar8 = 0;
  lpBaseAddress = MapViewOfFileEx(hFileMappingObject,0xf001f,0,0,0x80,pvVar5);
  DVar2 = GetLastError();
  if (lpBaseAddress == (LPVOID)0x0) {
    cVar1 = FUN_18001dbc0(4);
    if (cVar1 != '\0') {
      uVar4 = FUN_18001db50();
      FUN_180015b40(uVar4,4,"[%s@%d] SHM_MapView fail, name %s, len %d, base addr %llp, error %x",
                    "CModuleRstCache::WriteExecuteCountInSharedMemory",CONCAT44(uVar8,0x647),param_2
                    ,0x80,pvVar5,DVar2);
      uVar10 = (undefined4)((ulonglong)pvVar5 >> 0x20);
    }
    pvVar5 = (LPVOID)FUN_1800cf160(param_1);
    uVar8 = 0;
    lpBaseAddress = MapViewOfFileEx(hFileMappingObject,0xf001f,0,0,0x80,pvVar5);
    DVar2 = GetLastError();
    if (lpBaseAddress != (LPVOID)0x0) goto LAB_1800cefb5;
    cVar1 = FUN_18001dbc0(4);
    if (cVar1 == '\0') goto LAB_1800cf05c;
    uVar4 = FUN_18001db50();
    pcVar6 = "[%s@%d] SHM_MapView fail, name %s, len %d, base addr %llp, error %x";
    uVar7 = CONCAT44(uVar8,0x64d);
  }
  else {
LAB_1800cefb5:
    cVar1 = FUN_18001dbc0(0);
    if (cVar1 != '\0') {
      uVar4 = FUN_18001db50();
      uVar9 = CONCAT44(uVar10,param_3);
      uVar7 = CONCAT44(uVar8,0x654);
      FUN_180015b40(uVar4,0,"[%s@%d] Write execute count, shared memory name %s, %d->%d",
                    "CModuleRstCache::WriteExecuteCountInSharedMemory",uVar7,param_2,
                    *(undefined4 *)((longlong)lpBaseAddress + 0x50),uVar9);
      uVar10 = (undefined4)((ulonglong)uVar9 >> 0x20);
      uVar8 = (undefined4)((ulonglong)uVar7 >> 0x20);
    }
    *(int *)((longlong)lpBaseAddress + 0x50) = param_3;
    BVar3 = UnmapViewOfFile(lpBaseAddress);
    if (((BVar3 != 0) || (DVar2 = GetLastError(), DVar2 == 0)) ||
       (cVar1 = FUN_18001dbc0(4), cVar1 == '\0')) goto LAB_1800cf05c;
    uVar4 = FUN_18001db50();
    pvVar5 = (LPVOID)CONCAT44(uVar10,DVar2);
    pcVar6 = "[%s@%d] SHM_UnMapView fail, name %s, len %d, nret %d, error %x";
    uVar7 = CONCAT44(uVar8,0x65a);
  }
  FUN_180015b40(uVar4,4,pcVar6,"CModuleRstCache::WriteExecuteCountInSharedMemory",uVar7,param_2,0x80
                ,pvVar5,DVar2);
  uVar10 = (undefined4)((ulonglong)pvVar5 >> 0x20);
  uVar8 = (undefined4)((ulonglong)uVar7 >> 0x20);
LAB_1800cf05c:
  cVar1 = FUN_18001dbc0(0);
  if (cVar1 != '\0') {
    uVar4 = FUN_18001db50();
    uVar7 = CONCAT44(uVar8,0x660);
    FUN_180015b40(uVar4,0,"[%s@%d] SHM_CloseMapping %s",
                  "CModuleRstCache::WriteExecuteCountInSharedMemory",uVar7,param_2);
    uVar8 = (undefined4)((ulonglong)uVar7 >> 0x20);
  }
  BVar3 = CloseHandle(hFileMappingObject);
  if (((BVar3 == 0) && (DVar2 = GetLastError(), DVar2 != 0)) &&
     (cVar1 = FUN_18001dbc0(4), cVar1 != '\0')) {
    uVar4 = FUN_18001db50();
    FUN_180015b40(uVar4,4,"[%s@%d] SHM_CloseMapping fail, name %s, nret %d, error %x",
                  "CModuleRstCache::WriteExecuteCountInSharedMemory",CONCAT44(uVar8,0x664),param_2,
                  DVar2,CONCAT44(uVar10,DVar2));
  }
  return;
}

