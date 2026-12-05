
longlong FUN_1801b0850(longlong *param_1,longlong param_2,longlong param_3)

{
  longlong lVar1;
  
  LOCK();
  lVar1 = *param_1;
  if (param_2 == lVar1) {
    *param_1 = param_3;
    lVar1 = param_2;
  }
  UNLOCK();
  return lVar1;
}

