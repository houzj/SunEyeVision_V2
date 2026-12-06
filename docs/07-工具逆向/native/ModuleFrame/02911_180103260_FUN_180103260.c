
undefined8 FUN_180103260(longlong *param_1,longlong *param_2)

{
  int iVar1;
  longlong *plVar2;
  longlong lVar3;
  char *_Str2;
  char *_Str1;
  
  plVar2 = (longlong *)(**(code **)(*param_2 + 0x10))(param_2);
  if (plVar2 == (longlong *)0x0) {
    return 0;
  }
  lVar3 = (**(code **)(*param_1 + 0x30))(param_1);
  if (lVar3 == 0) {
    _Str2 = (char *)FUN_1801022b0(param_1 + 3);
  }
  else {
    _Str2 = (char *)0x0;
  }
  lVar3 = (**(code **)(*plVar2 + 0x30))(plVar2);
  if (lVar3 == 0) {
    _Str1 = (char *)FUN_1801022b0(plVar2 + 3);
  }
  else {
    _Str1 = (char *)0x0;
  }
  if ((_Str1 != _Str2) && (iVar1 = strncmp(_Str1,_Str2,0x7fffffff), iVar1 != 0)) {
    return 0;
  }
  return 1;
}

