
bool FUN_1806ca340(undefined8 param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  longlong lVar1;
  int iVar2;
  longlong *plVar3;
  longlong lStackX_10;
  longlong alStackX_18 [2];
  undefined *puStack_30;
  code *pcStack_28;
  undefined1 uStack_20;
  
  if (lRam000000018085cdc0 != 2) {
    puStack_30 = &UNK_180761e68;
    pcStack_28 = FUN_1806d73a0;
    uStack_20 = 0;
    FUN_1806c0250(0x18085cdc0,&puStack_30,param_3,param_4,0xfffffffffffffffe);
    func_0x0001806e5570(&puStack_30);
  }
  plVar3 = plRam000000018085cdb8;
  lVar1 = *plRam000000018085cdb8;
  lStackX_10 = FUN_1806e15a0(plRam000000018085cdb8,param_1);
  if (lStackX_10 != *plVar3) {
    iVar2 = FUN_1805b2b90(param_1,lStackX_10 + 0x20);
    if (-1 < iVar2) {
      plVar3 = &lStackX_10;
      goto code_r0x0001806ca3e5;
    }
  }
  alStackX_18[0] = *plVar3;
  plVar3 = alStackX_18;
code_r0x0001806ca3e5:
  return *plVar3 != lVar1;
}

