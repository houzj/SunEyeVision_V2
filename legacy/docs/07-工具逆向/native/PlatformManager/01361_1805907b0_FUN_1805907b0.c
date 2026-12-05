
undefined8
FUN_1805907b0(undefined8 param_1,longlong param_2,ulonglong param_3,longlong param_4,
             longlong *param_5)

{
  char cVar1;
  int iVar2;
  undefined8 uVar3;
  longlong *plVar4;
  undefined *puVar5;
  uint uVar6;
  undefined8 in_stack_ffffffffffffffe8;
  undefined8 uVar8;
  undefined4 uVar9;
  ulonglong uVar7;
  
  uVar9 = (undefined4)((ulonglong)in_stack_ffffffffffffffe8 >> 0x20);
  if (((param_2 == 0) || (param_3 == 0)) || (param_4 == 0)) {
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      uVar3 = FUN_18057a310();
      FUN_18057a4b0(uVar3,4,&UNK_1807cb198,&UNK_1807cb250,CONCAT44(uVar9,0xb9));
    }
    return 0xe0000001;
  }
  iVar2 = FUN_1805909a0(param_1,param_4);
  if (iVar2 == 0) {
    param_5[2] = 0;
    plVar4 = param_5;
    if (0xf < (ulonglong)param_5[3]) {
      plVar4 = (longlong *)*param_5;
    }
    uVar6 = (int)param_3 - 0x54;
    uVar7 = (ulonglong)uVar6;
    *(undefined1 *)plVar4 = 0;
    if ((ulonglong)param_5[2] < uVar7) {
      FUN_180581f70(param_5,uVar7 - param_5[2],0);
    }
    else {
      param_5[2] = uVar7;
      if ((ulonglong)param_5[3] < 0x10) {
        *(undefined1 *)((longlong)param_5 + uVar7) = 0;
      }
      else {
        *(undefined1 *)(*param_5 + uVar7) = 0;
      }
    }
    uVar3 = func_0x000180577f10(param_5);
    FUN_180740840(param_2,param_3 & 0xffffffff,uVar3,uVar6,param_4);
    uVar9 = (undefined4)((ulonglong)param_4 >> 0x20);
    iVar2 = FUN_180590af0();
    if (iVar2 == 0) {
      return 0;
    }
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 == '\0') goto code_r0x0001805908eb;
    uVar3 = FUN_18057a310();
    uVar8 = CONCAT44(uVar9,0xd1);
    puVar5 = &UNK_1807cb270;
  }
  else {
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 == '\0') goto code_r0x0001805908eb;
    uVar3 = FUN_18057a310();
    uVar8 = CONCAT44(uVar9,0xc4);
    puVar5 = &UNK_1807cb2e8;
  }
  FUN_18057a4b0(uVar3,4,puVar5,&UNK_1807cb250,uVar8);
  uVar9 = (undefined4)((ulonglong)uVar8 >> 0x20);
code_r0x0001805908eb:
  if (iVar2 == -0x1ffff8e0) {
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      uVar3 = FUN_18057a310();
      FUN_18057a4b0(uVar3,4,&UNK_1807cb2a0,&UNK_1807cb250,CONCAT44(uVar9,0xdb));
    }
    uVar3 = 0xe0000721;
  }
  else {
    uVar3 = 0xe000071a;
  }
  return uVar3;
}

