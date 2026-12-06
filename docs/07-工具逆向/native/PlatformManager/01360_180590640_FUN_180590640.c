
int FUN_180590640(undefined8 param_1,longlong param_2,ulonglong param_3,longlong param_4,
                 longlong *param_5)

{
  char cVar1;
  int iVar2;
  longlong *plVar3;
  undefined8 uVar4;
  uint uVar5;
  undefined8 in_stack_ffffffffffffffe8;
  undefined4 uVar7;
  ulonglong uVar6;
  
  uVar7 = (undefined4)((ulonglong)in_stack_ffffffffffffffe8 >> 0x20);
  if (((param_2 != 0) && (param_3 != 0)) && (param_4 != 0)) {
    param_5[2] = 0;
    plVar3 = param_5;
    if (0xf < (ulonglong)param_5[3]) {
      plVar3 = (longlong *)*param_5;
    }
    uVar5 = (int)param_3 + 0x54;
    uVar6 = (ulonglong)uVar5;
    *(undefined1 *)plVar3 = 0;
    if ((ulonglong)param_5[2] < uVar6) {
      FUN_180581f70(param_5,uVar6 - param_5[2],0);
    }
    else {
      param_5[2] = uVar6;
      if ((ulonglong)param_5[3] < 0x10) {
        *(undefined1 *)((longlong)param_5 + uVar6) = 0;
      }
      else {
        *(undefined1 *)(*param_5 + uVar6) = 0;
      }
    }
    if (0xf < (ulonglong)param_5[3]) {
      param_5 = (longlong *)*param_5;
    }
    FUN_1807408e0(param_2,param_3 & 0xffffffff,param_5,uVar5,param_4);
    uVar7 = (undefined4)((ulonglong)param_4 >> 0x20);
    iVar2 = FUN_180590af0();
    if ((iVar2 != 0) && (cVar1 = FUN_18057a5b0(4), cVar1 != '\0')) {
      uVar4 = FUN_18057a310();
      FUN_18057a4b0(uVar4,4,&UNK_1807cb270,&UNK_1807cb220,CONCAT44(uVar7,0xa6));
    }
    return iVar2;
  }
  cVar1 = FUN_18057a5b0(4);
  if (cVar1 != '\0') {
    uVar4 = FUN_18057a310();
    FUN_18057a4b0(uVar4,4,&UNK_1807cb198,&UNK_1807cb220,CONCAT44(uVar7,0x88));
  }
  return -0x1fffffff;
}

