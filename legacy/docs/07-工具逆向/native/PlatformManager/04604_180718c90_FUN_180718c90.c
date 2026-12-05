
void FUN_180718c90(void)

{
  undefined8 *puVar1;
  longlong lVar2;
  undefined8 *puVar3;
  undefined8 *puVar4;
  undefined8 in_R9;
  
  if (cRam000000018085d135 == '\0') {
    cRam000000018085d135 = '\x01';
    FUN_1806e5b50(3000000,3000000,&UNK_18076dfe0,in_R9,0xfffffffffffffffe);
    FUN_1806d76d0(&UNK_18076e200,0x14ac);
    FUN_1806bc0d0(&UNK_18076dfb0,FUN_180719ed0);
    puVar1 = (undefined8 *)func_0x000180745d1e(0x30);
    puVar4 = (undefined8 *)0x0;
    puRam000000018085cea8 = puVar4;
    if (puVar1 != (undefined8 *)0x0) {
      *puVar1 = &UNK_18076ccf8;
      puVar1[1] = 0;
      puVar1[3] = 0;
      puVar1[4] = 0;
      puVar1[5] = 0;
      puVar1[2] = 0;
      puRam000000018085cea8 = puVar1;
    }
    lVar2 = func_0x000180745d1e(0xd8);
    puVar1 = puVar4;
    if (lVar2 != 0) {
      puVar1 = (undefined8 *)FUN_180706c70(lVar2);
    }
    puRam000000018085cf50 = puVar1;
    lVar2 = func_0x000180745d1e(0xe8);
    puVar1 = puVar4;
    if (lVar2 != 0) {
      puVar1 = (undefined8 *)FUN_1807069a0(lVar2);
    }
    puRam000000018085cf18 = puVar1;
    puVar1 = (undefined8 *)func_0x000180745d1e(0x20);
    puRam000000018085d128 = puVar4;
    if (puVar1 != (undefined8 *)0x0) {
      *puVar1 = &UNK_18076ce78;
      puVar1[1] = 0;
      *(undefined8 *)((longlong)puVar1 + 0x14) = 0;
      *(undefined4 *)((longlong)puVar1 + 0x1c) = 0;
      *(undefined4 *)(puVar1 + 2) = 0;
      puRam000000018085d128 = puVar1;
    }
    puVar1 = (undefined8 *)func_0x000180745d1e(0x20);
    puRam000000018085ceb8 = puVar4;
    if (puVar1 != (undefined8 *)0x0) {
      *puVar1 = &UNK_18076cf38;
      puVar1[1] = 0;
      *(undefined8 *)((longlong)puVar1 + 0x14) = 0;
      *(undefined4 *)((longlong)puVar1 + 0x1c) = 0;
      *(undefined4 *)(puVar1 + 2) = 0;
      puRam000000018085ceb8 = puVar1;
    }
    puVar3 = (undefined8 *)func_0x000180745d1e(0x58);
    puVar1 = puVar4;
    if (puVar3 != (undefined8 *)0x0) {
      *puVar3 = &UNK_18076d0b8;
      puVar3[1] = 0;
      FUN_180717880(puVar3);
      puVar1 = puVar3;
    }
    puRam000000018085d120 = puVar1;
    puVar3 = (undefined8 *)func_0x000180745d1e(0x28);
    puVar1 = puVar4;
    if (puVar3 != (undefined8 *)0x0) {
      *puVar3 = &UNK_18076d178;
      puVar3[1] = 0;
      FUN_180717bc0(puVar3);
      puVar1 = puVar3;
    }
    puRam000000018085cec0 = puVar1;
    puVar3 = (undefined8 *)func_0x000180745d1e(0x40);
    puVar1 = puVar4;
    if (puVar3 != (undefined8 *)0x0) {
      *puVar3 = &UNK_18076d238;
      puVar3[1] = 0;
      puVar3[4] = 0;
      puVar3[5] = 0;
      puVar3[6] = 0;
      FUN_180717780(puVar3);
      puVar1 = puVar3;
    }
    puRam000000018085ced8 = puVar1;
    puVar3 = (undefined8 *)func_0x000180745d1e(0x30);
    puVar1 = puVar4;
    if (puVar3 != (undefined8 *)0x0) {
      *puVar3 = &UNK_18076d2f8;
      puVar3[1] = 0;
      FUN_180717800(puVar3);
      puVar1 = puVar3;
    }
    puRam000000018085cef8 = puVar1;
    puVar3 = (undefined8 *)func_0x000180745d1e(0x40);
    puVar1 = puVar4;
    if (puVar3 != (undefined8 *)0x0) {
      *puVar3 = &UNK_18076d3b8;
      puVar3[1] = 0;
      puVar3[4] = 0;
      puVar3[5] = 0;
      puVar3[6] = 0;
      FUN_180717c40(puVar3);
      puVar1 = puVar3;
    }
    puRam000000018085cf20 = puVar1;
    puVar3 = (undefined8 *)func_0x000180745d1e(0x40);
    puVar1 = puVar4;
    if (puVar3 != (undefined8 *)0x0) {
      *puVar3 = &UNK_18076d478;
      puVar3[1] = 0;
      FUN_180717b20(puVar3);
      puVar1 = puVar3;
    }
    puRam000000018085cf40 = puVar1;
    lVar2 = func_0x000180745d1e(0x80);
    puVar1 = puVar4;
    if (lVar2 != 0) {
      puVar1 = (undefined8 *)FUN_180706d10(lVar2);
    }
    puRam000000018085cef0 = puVar1;
    puVar3 = (undefined8 *)func_0x000180745d1e(0x50);
    puVar1 = puVar4;
    if (puVar3 != (undefined8 *)0x0) {
      *puVar3 = &UNK_18076d5f8;
      FUN_18072ea50(puVar3 + 1);
      puVar3[4] = 0;
      puVar3[6] = 0;
      puVar3[7] = 0;
      puVar3[8] = 0;
      puVar3[5] = 0;
      *(undefined4 *)(puVar3 + 9) = 0;
      puVar1 = puVar3;
    }
    puRam000000018085cf10 = puVar1;
    lVar2 = func_0x000180745d1e(0x58);
    puVar1 = puVar4;
    if (lVar2 != 0) {
      puVar1 = (undefined8 *)FUN_180706c10(lVar2);
    }
    puRam000000018085cf90 = puVar1;
    puVar3 = (undefined8 *)func_0x000180745d1e(0x48);
    puVar1 = puVar4;
    if (puVar3 != (undefined8 *)0x0) {
      *puVar3 = &UNK_18076d778;
      FUN_18072ea50(puVar3 + 1);
      puVar3[4] = 0;
      puVar3[6] = 0;
      puVar3[7] = 0;
      puVar3[8] = 0;
      puVar3[5] = 0;
      puVar1 = puVar3;
    }
    puRam000000018085ced0 = puVar1;
    puVar3 = (undefined8 *)func_0x000180745d1e(0x50);
    puVar1 = puVar4;
    if (puVar3 != (undefined8 *)0x0) {
      *puVar3 = &UNK_18076d838;
      FUN_18072ea50(puVar3 + 1);
      puVar3[4] = 0;
      puVar3[6] = 0;
      puVar3[7] = 0;
      puVar3[8] = 0;
      puVar3[5] = 0;
      *(undefined2 *)(puVar3 + 9) = 0;
      puVar1 = puVar3;
    }
    puRam000000018085cee0 = puVar1;
    puVar3 = (undefined8 *)func_0x000180745d1e(0x50);
    puVar1 = puVar4;
    if (puVar3 != (undefined8 *)0x0) {
      *puVar3 = &UNK_18076d8f8;
      FUN_18072ea50(puVar3 + 1);
      puVar3[4] = 0;
      puVar3[6] = 0;
      puVar3[7] = 0;
      puVar3[8] = 0;
      puVar3[5] = 0;
      *(undefined1 *)(puVar3 + 9) = 0;
      puVar1 = puVar3;
    }
    puRam000000018085cf08 = puVar1;
    puVar3 = (undefined8 *)func_0x000180745d1e(0x50);
    puVar1 = puVar4;
    if (puVar3 != (undefined8 *)0x0) {
      *puVar3 = &UNK_18076d9b8;
      FUN_18072ea50(puVar3 + 1);
      puVar3[4] = 0;
      puVar3[6] = 0;
      puVar3[7] = 0;
      puVar3[8] = 0;
      puVar3[5] = 0;
      *(undefined1 *)(puVar3 + 9) = 0;
      puVar1 = puVar3;
    }
    puRam000000018085cf30 = puVar1;
    puVar3 = (undefined8 *)func_0x000180745d1e(0x50);
    puVar1 = puVar4;
    if (puVar3 != (undefined8 *)0x0) {
      *puVar3 = &UNK_18076da78;
      FUN_18072ea50(puVar3 + 1);
      puVar3[4] = 0;
      puVar3[6] = 0;
      puVar3[7] = 0;
      puVar3[8] = 0;
      puVar3[5] = 0;
      *(undefined1 *)(puVar3 + 9) = 0;
      puVar1 = puVar3;
    }
    puRam000000018085d118 = puVar1;
    puVar3 = (undefined8 *)func_0x000180745d1e(0x60);
    puVar1 = puVar4;
    if (puVar3 != (undefined8 *)0x0) {
      *puVar3 = &UNK_18076dbf8;
      puVar3[1] = 0;
      puVar3[3] = 0;
      puVar3[4] = 0;
      puVar3[5] = 0;
      FUN_180717d40(puVar3);
      puVar1 = puVar3;
    }
    puRam000000018085cee8 = puVar1;
    puVar3 = (undefined8 *)func_0x000180745d1e(0x28);
    puVar1 = puVar4;
    if (puVar3 != (undefined8 *)0x0) {
      *puVar3 = &UNK_18076db38;
      puVar3[1] = 0;
      FUN_180717de0(puVar3);
      puVar1 = puVar3;
    }
    puRam000000018085ceb0 = puVar1;
    puVar1 = (undefined8 *)func_0x000180745d1e(0x30);
    puRam000000018085cf38 = puVar4;
    if (puVar1 != (undefined8 *)0x0) {
      *puVar1 = &UNK_18076dd78;
      puVar1[1] = 0;
      puVar1[3] = 0;
      puVar1[4] = 0;
      puVar1[5] = 0;
      puVar1[2] = 0;
      puRam000000018085cf38 = puVar1;
    }
    lVar2 = func_0x000180745d1e(0x70);
    puVar1 = puVar4;
    if (lVar2 != 0) {
      puVar1 = (undefined8 *)FUN_180706fa0(lVar2);
    }
    puRam000000018085cf00 = puVar1;
    puVar1 = (undefined8 *)func_0x000180745d1e(0x30);
    puRam000000018085cec8 = puVar4;
    if (puVar1 != (undefined8 *)0x0) {
      *puVar1 = &UNK_18076def8;
      puVar1[1] = 0;
      puVar1[3] = 0;
      puVar1[4] = 0;
      puVar1[5] = 0;
      puVar1[2] = 0;
      puRam000000018085cec8 = puVar1;
    }
    puVar1 = (undefined8 *)func_0x000180745d1e(0x40);
    if (puVar1 != (undefined8 *)0x0) {
      *puVar1 = &UNK_18076de38;
      puVar1[1] = 0;
      puVar1[3] = 0;
      puVar1[4] = 0;
      FUN_180717aa0(puVar1);
      puVar4 = puVar1;
    }
    puVar1 = puRam000000018085cf50;
    puRam000000018085cf48 = puVar4;
    if (puRam000000018085cef0 == (undefined8 *)0x0) {
      FUN_180718c90();
    }
    puVar1[0x18] = puRam000000018085cef0;
    if (puRam000000018085cf38 == (undefined8 *)0x0) {
      FUN_180718c90();
    }
    puVar1[0x19] = puRam000000018085cf38;
    puVar4 = puRam000000018085cf18;
    if (puRam000000018085cf10 == (undefined8 *)0x0) {
      FUN_180718c90();
    }
    puVar4[0x16] = puRam000000018085cf10;
    puVar4 = puRam000000018085d120;
    if (puRam000000018085cf90 == (undefined8 *)0x0) {
      FUN_180718c90();
    }
    puVar4[10] = puRam000000018085cf90;
    puVar4 = puRam000000018085cec0;
    if (puRam000000018085ced0 == (undefined8 *)0x0) {
      FUN_180718c90();
    }
    puVar4[4] = puRam000000018085ced0;
    puVar4 = puRam000000018085ced8;
    if (puRam000000018085cee0 == (undefined8 *)0x0) {
      FUN_180718c90();
    }
    puVar4[7] = puRam000000018085cee0;
    puVar4 = puRam000000018085cef8;
    if (puRam000000018085cf08 == (undefined8 *)0x0) {
      FUN_180718c90();
    }
    puVar4[4] = puRam000000018085cf08;
    puVar4 = puRam000000018085cf20;
    if (puRam000000018085cf30 == (undefined8 *)0x0) {
      FUN_180718c90();
    }
    puVar4[7] = puRam000000018085cf30;
    puVar4 = puRam000000018085cf40;
    if (puRam000000018085d118 == (undefined8 *)0x0) {
      FUN_180718c90();
    }
    puVar4[6] = puRam000000018085d118;
    FUN_1806e5a50(FUN_18071a270);
  }
  return;
}

