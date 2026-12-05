
void FUN_18018f980(longlong *param_1)

{
  longlong *plVar1;
  longlong lVar2;
  longlong lVar3;
  undefined1 local_18 [16];
  
  plVar1 = (longlong *)*param_1;
  if ((longlong *)*plVar1 != plVar1) {
    lVar2 = plVar1[1];
    do {
      lVar3 = *(longlong *)*param_1;
      FUN_180170b20(param_1,local_18,lVar3 + 0x10,lVar3);
    } while (lVar3 != lVar2);
  }
  return;
}

