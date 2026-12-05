
void FUN_180572170(void)

{
  undefined8 *puVar1;
  undefined8 *puVar2;
  longlong lVar3;
  undefined8 *puVar4;
  undefined8 in_R9;
  
  if (cRam0000000180879150 == '\0') {
    cRam0000000180879150 = '\x01';
    FUN_1806e5b50(3000000,3000000,&UNK_1807c5460,in_R9,0xfffffffffffffffe);
    FUN_1806d76d0(&UNK_1807c54c0,0x387);
    FUN_1806bc0d0(&UNK_1807c5450,FUN_180571e10);
    puVar1 = (undefined8 *)__2_YAPEAX_K_Z(0x28);
    if (puVar1 == (undefined8 *)0x0) {
      puVar1 = (undefined8 *)0x0;
    }
    else {
      *puVar1 = &UNK_1807c5ab0;
      puVar1[1] = 0;
      FUN_180572550(puVar1);
    }
    puVar4 = (undefined8 *)0x0;
    puRam0000000180879240 = puVar1;
    puVar1 = (undefined8 *)__2_YAPEAX_K_Z(0x30);
    puRam0000000180879230 = puVar4;
    if (puVar1 != (undefined8 *)0x0) {
      *puVar1 = &UNK_1807c5fa0;
      puVar1[1] = 0;
      puVar1[3] = 0;
      puVar1[4] = 0;
      puVar1[5] = 0;
      puVar1[2] = 0;
      puRam0000000180879230 = puVar1;
    }
    puVar1 = (undefined8 *)__2_YAPEAX_K_Z(0x28);
    puRam0000000180879168 = puVar4;
    if (puVar1 != (undefined8 *)0x0) {
      *puVar1 = &UNK_1807c6060;
      puVar1[1] = 0;
      *(undefined8 *)((longlong)puVar1 + 0x14) = 0;
      *(undefined4 *)((longlong)puVar1 + 0x1c) = 0;
      puVar1[4] = 0;
      *(undefined4 *)(puVar1 + 2) = 0;
      puRam0000000180879168 = puVar1;
    }
    puVar1 = (undefined8 *)__2_YAPEAX_K_Z(0x30);
    puRam0000000180879158 = puVar4;
    if (puVar1 != (undefined8 *)0x0) {
      *puVar1 = &UNK_1807c5d10;
      puVar1[1] = 0;
      puVar1[3] = 0;
      puVar1[4] = 0;
      puVar1[5] = 0;
      puVar1[2] = 0;
      puRam0000000180879158 = puVar1;
    }
    puVar2 = (undefined8 *)__2_YAPEAX_K_Z(0x48);
    puVar1 = puVar4;
    if (puVar2 != (undefined8 *)0x0) {
      *puVar2 = &UNK_1807c5b70;
      puVar2[1] = 0;
      FUN_180574170(puVar2);
      puVar1 = puVar2;
    }
    puRam0000000180879180 = puVar1;
    puVar2 = (undefined8 *)__2_YAPEAX_K_Z(0x28);
    puVar1 = puVar4;
    if (puVar2 != (undefined8 *)0x0) {
      *puVar2 = &UNK_1807c6120;
      puVar2[1] = 0;
      FUN_180574e80(puVar2);
      puVar1 = puVar2;
    }
    puRam0000000180879170 = puVar1;
    puVar1 = (undefined8 *)__2_YAPEAX_K_Z(0x40);
    puRam0000000180879238 = puVar4;
    if (puVar1 != (undefined8 *)0x0) {
      *puVar1 = &UNK_1807c5c50;
      puVar1[1] = 0;
      puVar1[3] = 0;
      puVar1[4] = 0;
      puVar1[5] = 0;
      puVar1[6] = 0;
      puVar1[2] = 0;
      *(undefined4 *)(puVar1 + 7) = 0;
      puRam0000000180879238 = puVar1;
    }
    puVar2 = (undefined8 *)__2_YAPEAX_K_Z(0x30);
    puVar1 = puVar4;
    if (puVar2 != (undefined8 *)0x0) {
      *puVar2 = &UNK_1807c5ed0;
      puVar2[1] = 0;
      puVar2[3] = 0;
      puVar2[4] = 0;
      puVar2[5] = 0;
      FUN_180575ed0(puVar2);
      puVar1 = puVar2;
    }
    puRam0000000180879178 = puVar1;
    puVar1 = (undefined8 *)__2_YAPEAX_K_Z(0x30);
    puRam0000000180879248 = puVar4;
    if (puVar1 != (undefined8 *)0x0) {
      *puVar1 = &UNK_1807c5df0;
      puVar1[1] = 0;
      puVar1[3] = 0;
      puVar1[4] = 0;
      puVar1[2] = 0;
      *(undefined4 *)(puVar1 + 5) = 0;
      puRam0000000180879248 = puVar1;
    }
    lVar3 = __2_YAPEAX_K_Z(0x80);
    if (lVar3 != 0) {
      puVar4 = (undefined8 *)FUN_180576bf0(lVar3);
    }
    puVar1 = puRam0000000180879168;
    puRam0000000180879160 = puVar4;
    if (puRam0000000180879230 == (undefined8 *)0x0) {
      FUN_180572170();
    }
    puVar4 = puRam0000000180879230;
    puVar1[4] = puRam0000000180879230;
    puVar1 = puRam0000000180879180;
    if (puVar4 == (undefined8 *)0x0) {
      FUN_180572170();
      puVar4 = puRam0000000180879230;
    }
    puVar2 = puRam0000000180879180;
    puVar1[7] = puVar4;
    puVar1 = puRam0000000180879170;
    if (puVar2 == (undefined8 *)0x0) {
      FUN_180572170();
      puVar2 = puRam0000000180879180;
    }
    puVar1[3] = puVar2;
    FUN_1806e5a50(FUN_180571fa0);
  }
  return;
}

