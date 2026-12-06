
void FUN_1806e1ff0(longlong *param_1)

{
  longlong *plVar1;
  longlong lVar2;
  longlong lVar3;
  undefined1 auStack_18 [16];
  
  plVar1 = (longlong *)*param_1;
  if ((longlong *)*plVar1 != plVar1) {
    lVar2 = plVar1[1];
    do {
      lVar3 = *(longlong *)*param_1;
      FUN_1806c29e0(param_1,auStack_18,lVar3 + 0x10,lVar3);
    } while (lVar3 != lVar2);
  }
  return;
}

