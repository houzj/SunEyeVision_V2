
undefined8 *
FUN_180647e60(undefined8 *param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  longlong lVar1;
  longlong lVar2;
  undefined4 uVar3;
  undefined8 uVar4;
  
  uVar4 = 0xfffffffffffffffe;
  uVar3 = 0;
  lVar1 = __2_YAPEAX_K_Z(0x78);
  lVar2 = 0;
  if (lVar1 != 0) {
    lVar2 = FUN_180648d20(lVar1,param_2,param_3,param_4,uVar3,uVar4,lVar1);
  }
  *param_1 = 0;
  param_1[1] = 0;
  FUN_180583d90(param_1,lVar2 + 0x10,lVar2);
  return param_1;
}

