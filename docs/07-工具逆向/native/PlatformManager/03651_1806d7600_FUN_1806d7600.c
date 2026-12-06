
void FUN_1806d7600(undefined8 param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  undefined8 *puVar1;
  undefined8 uVar2;
  code *pcStackX_8;
  undefined8 *puStackX_10;
  undefined *puStack_20;
  code *pcStack_18;
  undefined1 uStack_10;
  
  pcStack_18 = (code *)0xfffffffffffffffe;
  pcStackX_8 = (code *)func_0x000180745d1e(0x1d0);
  uVar2 = 0;
  if (pcStackX_8 != (code *)0x0) {
    uVar2 = FUN_1806c7070(pcStackX_8);
  }
  pcStackX_8 = FUN_1806d4340;
  uRam000000018085cd90 = uVar2;
  if (lRam000000018085ce08 != 2) {
    puStack_20 = &UNK_180761e68;
    pcStack_18 = FUN_1806e59b0;
    uStack_10 = 0;
    FUN_1806c0250(0x18085ce08,&puStack_20,param_3,param_4,0xfffffffffffffffe);
  }
  puVar1 = puRam000000018085ce00;
  puStackX_10 = puRam000000018085ce00;
  EnterCriticalSection(*puRam000000018085ce00);
  FUN_1806e60f0(uRam000000018085cdf8,&pcStackX_8);
                    /* WARNING: Could not recover jumptable at 0x0001806e5acf. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  LeaveCriticalSection(*puVar1);
  return;
}

