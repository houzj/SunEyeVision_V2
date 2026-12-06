
longlong FUN_18071e7d0(longlong param_1,longlong param_2,longlong param_3)

{
  longlong lVar1;
  
  lVar1 = (param_2 - param_1 >> 3) * 8;
  memmove(param_3,param_1,lVar1);
  return lVar1 + param_3;
}

