
longlong FUN_1800010d8(undefined8 param_1)

{
  longlong lVar1;
  longlong lVar2;
  
  lVar1 = func_0x00018074668e();
  lVar2 = (*pcRam00000001808521f8)(lVar1 + 1);
  if (lVar2 != 0) {
    func_0x000180746604(lVar2,param_1,lVar1 + 1);
  }
  return lVar2;
}

