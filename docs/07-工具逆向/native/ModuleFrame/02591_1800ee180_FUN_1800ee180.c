
longlong FUN_1800ee180(undefined8 param_1,undefined8 param_2,undefined8 *param_3)

{
  longlong lVar1;
  
  lVar1 = FUN_1800ee420();
  *(undefined2 *)(lVar1 + 0x18) = 0;
  if ((undefined4 *)(lVar1 + 0x1c) != (undefined4 *)0x0) {
    *(undefined4 *)(lVar1 + 0x1c) = *(undefined4 *)*param_3;
    memset((void *)(lVar1 + 0x20),0,0x468);
  }
  return lVar1;
}

