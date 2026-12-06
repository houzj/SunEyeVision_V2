
longlong FUN_1806faa90(longlong param_1,longlong param_2,undefined8 param_3)

{
  undefined8 *puVar1;
  longlong lVar2;
  longlong lVar3;
  longlong lStackX_8;
  undefined1 auStack_18 [16];
  
  lVar3 = 0;
  lVar2 = *(longlong *)(*(longlong *)(param_1 + 0x20) + param_2 * 8);
  while (lVar2 != 0) {
    lStackX_8 = lVar2;
    FUN_1806f97d0(param_3,auStack_18,0,&lStackX_8,uRam000000018085ce94);
    puVar1 = (undefined8 *)(lVar2 + 0x18);
    lVar2 = *(longlong *)(lVar2 + 0x18);
    lVar3 = lVar3 + 1;
    *puVar1 = 0;
  }
  return lVar3;
}

