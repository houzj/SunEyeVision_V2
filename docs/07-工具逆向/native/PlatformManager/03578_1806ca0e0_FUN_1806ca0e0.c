
longlong FUN_1806ca0e0(longlong param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  longlong *plVar1;
  longlong *plVar2;
  longlong lVar3;
  ulonglong *puVar4;
  longlong lStackX_8;
  undefined8 uVar5;
  
  uVar5 = 0xfffffffffffffffe;
  lStackX_8 = func_0x000180745d1e(0x1d0);
  if (lStackX_8 == 0) {
    lVar3 = 0;
  }
  else {
    lVar3 = FUN_1806c7070(lStackX_8);
  }
  puVar4 = (ulonglong *)(param_1 + 0x108);
  plVar1 = *(longlong **)(param_1 + 0x110);
  lStackX_8 = lVar3;
  if ((&lStackX_8 < plVar1) && (plVar2 = (longlong *)*puVar4, plVar2 <= &lStackX_8)) {
    if (plVar1 == *(longlong **)(param_1 + 0x118)) {
      FUN_1806e2250(puVar4,1,param_3,param_4,uVar5);
    }
    if (*(undefined8 **)(param_1 + 0x110) != (undefined8 *)0x0) {
      **(undefined8 **)(param_1 + 0x110) =
           *(undefined8 *)(*puVar4 + ((longlong)&lStackX_8 - (longlong)plVar2 >> 3) * 8);
    }
  }
  else {
    if (plVar1 == *(longlong **)(param_1 + 0x118)) {
      FUN_1806e2250(puVar4,1,param_3,param_4,uVar5);
    }
    if (*(longlong **)(param_1 + 0x110) != (longlong *)0x0) {
      **(longlong **)(param_1 + 0x110) = lVar3;
    }
  }
  *(longlong *)(param_1 + 0x110) = *(longlong *)(param_1 + 0x110) + 8;
  return lVar3;
}

