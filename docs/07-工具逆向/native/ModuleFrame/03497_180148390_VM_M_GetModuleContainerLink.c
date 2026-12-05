
undefined8
VM_M_GetModuleContainerLink(int *param_1,undefined8 param_2,undefined4 param_3,undefined8 param_4)

{
  char cVar1;
  undefined8 uVar2;
  int iVar3;
  undefined8 in_stack_ffffffffffffffe8;
  undefined4 uVar4;
  
                    /* 0x148390  108  VM_M_GetModuleContainerLink */
  uVar4 = (undefined4)((ulonglong)in_stack_ffffffffffffffe8 >> 0x20);
  if ((DAT_1802b3ac8 & 1) == 0) {
    DAT_1802b3ac8 = DAT_1802b3ac8 | 1;
    FUN_1800b5450();
    atexit((_func_5014 *)&LAB_180202e80);
  }
  iVar3 = -1;
  if (param_1 != (int *)0x0) {
    iVar3 = *param_1;
  }
  cVar1 = FUN_18001dbc0(0);
  if (cVar1 != '\0') {
    uVar2 = FUN_18001db50();
    FUN_180015b40(uVar2,0,"[%s@%d] VM_M_GetModuleContainerLink(nModuleId=%d)",
                  "VM_M_GetModuleContainerLink",CONCAT44(uVar4,0xb7b),iVar3);
  }
  if (iVar3 == -1) {
    uVar2 = 0xe0000302;
  }
  else {
    if ((DAT_1802b2888 & 1) == 0) {
      DAT_1802b2888 = DAT_1802b2888 | 1;
      FUN_180108350();
      atexit(thunk_FUN_180108610);
    }
    FUN_18011a240(&DAT_1802b2890,iVar3,param_2,param_3,param_4);
    uVar2 = 0;
  }
  return uVar2;
}

