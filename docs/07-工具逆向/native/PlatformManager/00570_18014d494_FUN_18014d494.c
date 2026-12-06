
undefined8
FUN_18014d494(undefined8 param_1,longlong param_2,undefined8 param_3,undefined4 param_4,
             undefined8 param_5)

{
  undefined8 uVar1;
  
  uVar1 = *(undefined8 *)(param_2 + 0x10);
  if ((*(uint *)(param_2 + 0x38) & 0x10000) == 0) {
    FUN_180148670(uVar1,0x24);
  }
  else {
    if (*(int *)(param_2 + 0x18) == 7) {
      uVar1 = FUN_18014b544(uVar1,param_1,param_2,param_3,param_4,param_5);
      return uVar1;
    }
    if (*(int *)(param_2 + 0x18) == 0xc) {
      uVar1 = FUN_18014e444(uVar1,param_1,param_2,param_3,param_4,param_5);
      return uVar1;
    }
    if (*(int *)(param_2 + 0x18) == 0xe) {
      uVar1 = FUN_180151b48(uVar1,param_1,param_2,param_3,param_4,param_5);
      return uVar1;
    }
    FUN_180148494(uVar1,0x2726);
  }
  return 0xffffffff;
}

