
void FUN_1800f0570(undefined8 *param_1)

{
  char cVar1;
  BOOL BVar2;
  DWORD DVar3;
  undefined8 uVar4;
  undefined8 uVar5;
  undefined8 *puVar6;
  undefined8 in_stack_ffffffffffffffd8;
  undefined4 uVar7;
  
  uVar7 = (undefined4)((ulonglong)in_stack_ffffffffffffffd8 >> 0x20);
  if (((LPCVOID)param_1[6] != (LPCVOID)0x0) && (param_1[5] != 0)) {
    DVar3 = 0;
    BVar2 = UnmapViewOfFile((LPCVOID)param_1[6]);
    if (BVar2 == 0) {
      DVar3 = GetLastError();
    }
    cVar1 = FUN_18001dbc0(0);
    if (cVar1 != '\0') {
      puVar6 = param_1;
      if (0xf < (ulonglong)param_1[3]) {
        puVar6 = (undefined8 *)*param_1;
      }
      uVar4 = FUN_18001db50();
      uVar5 = param_1[5];
      FUN_180015b40(uVar4,0,"[%s@%d] Unmap shared memory %s, size = %d, err = %d",
                    "CImageSharedMemInfo::~CImageSharedMemInfo",0x161,puVar6,uVar5,DVar3);
      uVar7 = (undefined4)((ulonglong)uVar5 >> 0x20);
    }
    if ((DVar3 != 0) && (cVar1 = FUN_18001dbc0(4), cVar1 != '\0')) {
      puVar6 = param_1;
      if (0xf < (ulonglong)param_1[3]) {
        puVar6 = (undefined8 *)*param_1;
      }
      uVar5 = FUN_18001db50();
      FUN_180015b40(uVar5,4,"[%s@%d] SHM_UnMapView %s fail",
                    "CImageSharedMemInfo::~CImageSharedMemInfo",0x164,puVar6);
    }
  }
  if ((HANDLE)param_1[4] != (HANDLE)0xffffffffffffffff) {
    DVar3 = 0;
    BVar2 = CloseHandle((HANDLE)param_1[4]);
    if (BVar2 == 0) {
      DVar3 = GetLastError();
    }
    cVar1 = FUN_18001dbc0(0);
    if (cVar1 != '\0') {
      puVar6 = param_1;
      if (0xf < (ulonglong)param_1[3]) {
        puVar6 = (undefined8 *)*param_1;
      }
      uVar5 = FUN_18001db50();
      uVar4 = CONCAT44(uVar7,DVar3);
      FUN_180015b40(uVar5,0,"[%s@%d] Release shared memory %s, err = %d",
                    "CImageSharedMemInfo::~CImageSharedMemInfo",0x16b,puVar6,uVar4);
      uVar7 = (undefined4)((ulonglong)uVar4 >> 0x20);
    }
    if ((DVar3 != 0) && (cVar1 = FUN_18001dbc0(4), cVar1 != '\0')) {
      puVar6 = param_1;
      if (0xf < (ulonglong)param_1[3]) {
        puVar6 = (undefined8 *)*param_1;
      }
      uVar5 = FUN_18001db50();
      FUN_180015b40(uVar5,4,"[%s@%d] SHM_CloseMapping %s fail",
                    "CImageSharedMemInfo::~CImageSharedMemInfo",0x16e,puVar6);
    }
  }
  LOCK();
  DAT_1802b21f4 = DAT_1802b21f4 + -1;
  UNLOCK();
  cVar1 = FUN_18001dbc0(1);
  if (cVar1 != '\0') {
    puVar6 = param_1;
    if (0xf < (ulonglong)param_1[3]) {
      puVar6 = (undefined8 *)*param_1;
    }
    uVar5 = FUN_18001db50();
    FUN_180015b40(uVar5,1,"[%s@%d] Destroy %s, remain %d",
                  "CImageSharedMemInfo::~CImageSharedMemInfo",0x172,puVar6,
                  CONCAT44(uVar7,DAT_1802b21f4));
  }
  if (0xf < (ulonglong)param_1[3]) {
    operator_delete((void *)*param_1);
  }
  param_1[3] = 0xf;
  param_1[2] = 0;
  *(undefined1 *)param_1 = 0;
  return;
}

