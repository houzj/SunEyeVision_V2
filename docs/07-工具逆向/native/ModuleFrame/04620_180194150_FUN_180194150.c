
undefined1 *
FUN_180194150(longlong *param_1,undefined1 *param_2,undefined8 param_3,undefined8 param_4)

{
  longlong lVar1;
  longlong lVar2;
  
  lVar1 = *param_1;
  if (lVar1 == 0) {
    *(undefined8 *)(param_2 + 0x10) = 0;
    *(undefined8 *)(param_2 + 0x18) = 0xf;
    *param_2 = 0;
    return param_2;
  }
  lVar2 = param_1[1];
  *(undefined8 *)(param_2 + 0x18) = 0xf;
  *(undefined8 *)(param_2 + 0x10) = 0;
  *param_2 = 0;
  FUN_180006300(param_2,lVar1,lVar2,param_4,0);
  return param_2;
}

