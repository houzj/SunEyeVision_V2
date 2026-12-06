
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180723860(longlong param_1,undefined8 param_2)

{
  undefined8 **ppuVar1;
  undefined8 **ppuVar2;
  undefined8 *puVar3;
  undefined8 uVar4;
  ulonglong *puVar5;
  undefined8 *puVar6;
  undefined1 auStack_a8 [32];
  undefined1 auStack_88 [8];
  undefined8 *puStack_80;
  undefined4 uStack_78;
  undefined8 uStack_70;
  undefined8 uStack_68;
  undefined1 auStack_60 [56];
  ulonglong uStack_28;
  
  uStack_68 = 0xfffffffffffffffe;
  uStack_28 = _DAT_1808559e0 ^ (ulonglong)auStack_a8;
  puVar6 = (undefined8 *)0x0;
  uStack_78 = 0;
  uStack_70 = param_2;
  puVar3 = (undefined8 *)func_0x000180745d1e(0x20);
  if (puVar3 != (undefined8 *)0x0) {
    *puVar3 = 0;
    puVar3[1] = 0;
    puStack_80 = puVar3;
    uVar4 = FUN_180727480(puVar3);
    *puVar3 = uVar4;
    puVar3[2] = 0;
    puVar3[3] = 0;
    uVar4 = FUN_180727430(puVar3 + 2);
    puVar3[2] = uVar4;
    puVar6 = puVar3;
  }
  puStack_80 = puVar6;
  puVar5 = (ulonglong *)FUN_18071fc80(param_1 + 0x10,&uStack_70);
  if (puVar5 == (ulonglong *)0x0) {
    auStack_88[0] = 0;
    uVar4 = func_0x0001806e5510(auStack_60,3,&UNK_180770460,0x9e);
    uStack_78 = 1;
    uVar4 = FUN_1806e5700(uVar4,&UNK_1807704a0);
    func_0x0001806e5630(auStack_88,uVar4);
    FUN_1806e55d0(auStack_60);
  }
  ppuVar1 = (undefined8 **)puVar5[1];
  if ((&puStack_80 < ppuVar1) && (ppuVar2 = (undefined8 **)*puVar5, ppuVar2 <= &puStack_80)) {
    if (ppuVar1 == (undefined8 **)puVar5[2]) {
      FUN_1807279b0(puVar5,1);
    }
    if ((undefined8 *)puVar5[1] != (undefined8 *)0x0) {
      *(undefined8 *)puVar5[1] =
           *(undefined8 *)(*puVar5 + ((longlong)&puStack_80 - (longlong)ppuVar2 >> 3) * 8);
    }
  }
  else {
    if (ppuVar1 == (undefined8 **)puVar5[2]) {
      FUN_1807279b0(puVar5,1);
    }
    if ((undefined8 *)puVar5[1] != (undefined8 *)0x0) {
      *(undefined8 *)puVar5[1] = puVar6;
    }
  }
  puVar5[1] = puVar5[1] + 8;
  FUN_180745b60(uStack_28 ^ (ulonglong)auStack_a8);
  return;
}

