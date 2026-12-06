
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805f25d0(longlong param_1,undefined8 param_2,undefined8 param_3)

{
  undefined4 uVar1;
  char cVar2;
  int iVar3;
  undefined8 uVar4;
  undefined1 *puVar5;
  undefined1 auStack_d8 [32];
  undefined1 *puStack_b8;
  undefined *puStack_b0;
  undefined8 uStack_98;
  undefined8 uStack_90;
  undefined1 auStack_88 [16];
  undefined1 uStack_78;
  undefined7 uStack_77;
  undefined8 uStack_68;
  ulonglong uStack_60;
  undefined1 uStack_58;
  undefined7 uStack_57;
  undefined8 uStack_48;
  ulonglong uStack_40;
  ulonglong uStack_38;
  
  uStack_98 = 0xfffffffffffffffe;
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_d8;
  LOCK();
  *(int *)(param_1 + 0x7d420) = *(int *)(param_1 + 0x7d420) + 1;
  UNLOCK();
  uVar1 = *(undefined4 *)(param_1 + 0x7d420);
  uStack_60 = 0xf;
  uStack_68 = 0;
  uStack_78 = 0;
  uStack_90 = param_3;
  FUN_180577de0(&uStack_78,&UNK_1807c90ad,0);
  uVar4 = FUN_1805b2c10(auStack_88,param_3);
  puStack_b8 = &uStack_78;
  FUN_180691d30(puStack_b8,param_2,uVar4,uVar1);
  uStack_40 = 0xf;
  uStack_48 = 0;
  uStack_58 = 0;
  FUN_180577de0(&uStack_58,&UNK_1807c90ad,0);
  puVar5 = &uStack_78;
  if (0xf < uStack_60) {
    puVar5 = (undefined1 *)CONCAT71(uStack_77,uStack_78);
  }
  puStack_b0 = (undefined *)((ulonglong)puStack_b0 & 0xffffffffffffff00);
  puStack_b8 = &uStack_58;
  iVar3 = FUN_1805de710(param_1,puVar5,uStack_68,uVar1);
  if (iVar3 == 0) {
    if (0xf < uStack_40) {
      __3_YAXPEAX_Z(CONCAT71(uStack_57,uStack_58));
    }
    uStack_40 = 0xf;
    uStack_48 = 0;
    uStack_58 = 0;
    if (0xf < uStack_60) {
      __3_YAXPEAX_Z(CONCAT71(uStack_77,uStack_78));
    }
    uStack_60 = 0xf;
    uStack_68 = 0;
    uStack_78 = 0;
    FUN_18059f380(param_3);
  }
  else {
    cVar2 = FUN_18057a5b0(4);
    if (cVar2 != '\0') {
      uVar4 = FUN_18057a310();
      puStack_b0 = &UNK_1807d59d8;
      puStack_b8 = (undefined1 *)CONCAT44(puStack_b8._4_4_,0x22b8);
      FUN_18057a4b0(uVar4,4,&UNK_1807cc748,&UNK_1807db710);
    }
    if (0xf < uStack_40) {
      __3_YAXPEAX_Z(CONCAT71(uStack_57,uStack_58));
    }
    uStack_40 = 0xf;
    uStack_48 = 0;
    uStack_58 = 0;
    if (0xf < uStack_60) {
      __3_YAXPEAX_Z(CONCAT71(uStack_77,uStack_78));
    }
    uStack_60 = 0xf;
    uStack_68 = 0;
    uStack_78 = 0;
    FUN_18059f380(param_3);
  }
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_d8);
  return;
}

