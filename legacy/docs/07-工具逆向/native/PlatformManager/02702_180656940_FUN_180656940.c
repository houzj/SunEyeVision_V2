
undefined8 FUN_180656940(longlong param_1,undefined8 *param_2,undefined8 *param_3)

{
  longlong lVar1;
  char cVar2;
  int iVar3;
  undefined8 uVar4;
  undefined8 *puVar5;
  undefined8 *puVar6;
  longlong lStackX_8;
  undefined8 in_stack_ffffffffffffffc0;
  undefined4 uVar7;
  undefined8 uVar8;
  
  uVar7 = (undefined4)((ulonglong)in_stack_ffffffffffffffc0 >> 0x20);
  uVar8 = 0xfffffffffffffffe;
  cVar2 = FUN_18057a5b0(2);
  if (cVar2 != '\0') {
    puVar5 = param_3;
    if (0xf < (ulonglong)param_3[3]) {
      puVar5 = (undefined8 *)*param_3;
    }
    puVar6 = param_2;
    if (0xf < (ulonglong)param_2[3]) {
      puVar6 = (undefined8 *)*param_2;
    }
    uVar4 = FUN_18057a310();
    FUN_18057a4b0(uVar4,2,&UNK_1807e50e8,&UNK_1807e5200,0x33e,
                  CONCAT44(uVar7,*(undefined4 *)(param_1 + 0x50)),puVar6,puVar5,uVar8);
  }
  lVar1 = param_1 + 0x1d8;
  if (lVar1 != 0) {
    EnterCriticalSection(lVar1);
  }
  iVar3 = FUN_1806564a0(param_1,param_3);
  if (iVar3 == 0) {
    cVar2 = FUN_18057a5b0(4);
    if (cVar2 != '\0') {
      if (0xf < (ulonglong)param_3[3]) {
        param_3 = (undefined8 *)*param_3;
      }
      uVar8 = FUN_18057a310();
      FUN_18057a4b0(uVar8,4,&UNK_1807e5118,&UNK_1807e5200,0x345,param_3);
    }
    uVar8 = 0;
  }
  else {
    uVar8 = 0;
    lStackX_8 = 0;
    iVar3 = FUN_180656230(param_1,param_2,&lStackX_8);
    if (iVar3 == 0) {
      if ((undefined8 *)(lStackX_8 + 0x10) != param_3) {
        FUN_180577f30((undefined8 *)(lStackX_8 + 0x10),param_3,0,0xffffffffffffffff);
      }
    }
    else {
      cVar2 = FUN_18057a5b0(4);
      if (cVar2 != '\0') {
        if (0xf < (ulonglong)param_2[3]) {
          param_2 = (undefined8 *)*param_2;
        }
        uVar8 = FUN_18057a310();
        FUN_18057a4b0(uVar8,4,&UNK_1807e5140,&UNK_1807e5200,0x34d,param_2);
      }
      uVar8 = 0xe0000001;
    }
  }
  if (lVar1 != 0) {
    LeaveCriticalSection(lVar1);
  }
  return uVar8;
}

