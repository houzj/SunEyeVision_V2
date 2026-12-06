
undefined8 FUN_18058b450(undefined8 *param_1,undefined8 param_2)

{
  char cVar1;
  undefined4 uVar2;
  int iVar3;
  longlong lVar4;
  undefined8 uVar5;
  undefined8 *puVar6;
  undefined8 in_stack_ffffffffffffffd8;
  undefined4 uVar7;
  undefined8 uVar8;
  
  uVar7 = (undefined4)((ulonglong)in_stack_ffffffffffffffd8 >> 0x20);
  uVar8 = 0xfffffffffffffffe;
  if (0xf < (ulonglong)param_1[3]) {
    param_1 = (undefined8 *)*param_1;
  }
  lVar4 = OpenFileMappingA(4,0,param_1);
  if (lVar4 == 0) {
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      uVar2 = GetLastError();
      uVar5 = FUN_18057a310();
      FUN_18057a4b0(uVar5,4,&UNK_1807ca2e8,&UNK_1807ca2d0,CONCAT44(uVar7,0x103),uVar2,uVar8);
    }
  }
  else {
    uVar7 = 0;
    puVar6 = (undefined8 *)MapViewOfFile(lVar4,4,0,0,0);
    if (puVar6 != (undefined8 *)0x0) {
      FUN_180577de0(param_2,puVar6 + 2,*puVar6);
      iVar3 = UnmapViewOfFile(puVar6);
      if (iVar3 == 0) {
        GetLastError();
      }
      iVar3 = CloseHandle(lVar4);
      if (iVar3 == 0) {
        GetLastError();
      }
      return 0;
    }
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      uVar2 = GetLastError();
      uVar8 = FUN_18057a310();
      FUN_18057a4b0(uVar8,4,&UNK_1807ca328,&UNK_1807ca2d0,CONCAT44(uVar7,0x10b),uVar2);
    }
    iVar3 = CloseHandle(lVar4);
    if (iVar3 == 0) {
      GetLastError();
      return 0xe0000002;
    }
  }
  return 0xe0000002;
}

