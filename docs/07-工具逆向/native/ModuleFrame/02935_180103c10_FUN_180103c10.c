
undefined4 FUN_180103c10(longlong param_1)

{
  longlong *plVar1;
  longlong lVar2;
  char *_Src;
  
  _Src = (char *)0x0;
  if (*(longlong **)(param_1 + 0x38) != (longlong *)0x0) {
    lVar2 = (**(code **)(**(longlong **)(param_1 + 0x38) + 0x10))();
    if (lVar2 != 0) {
      plVar1 = *(longlong **)(param_1 + 0x38);
      lVar2 = (**(code **)(*plVar1 + 0x30))(plVar1);
      if (lVar2 == 0) {
        _Src = (char *)FUN_1801022b0(plVar1 + 3);
      }
      sscanf_s(_Src,"%d");
    }
    return 0;
  }
  return 0;
}

