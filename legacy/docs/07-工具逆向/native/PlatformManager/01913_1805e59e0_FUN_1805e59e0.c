
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805e59e0(void)

{
  longlong lVar1;
  char cVar2;
  int iVar3;
  undefined8 uVar4;
  longlong lVar5;
  undefined1 *puVar7;
  undefined *puVar8;
  undefined1 auStack_b8 [32];
  undefined1 *puStack_98;
  undefined *puStack_90;
  undefined4 uStack_88;
  undefined4 uStack_84;
  undefined8 uStack_80;
  undefined1 uStack_78;
  undefined7 uStack_77;
  undefined8 uStack_68;
  ulonglong uStack_60;
  char acStack_58 [64];
  ulonglong uStack_18;
  longlong lVar6;
  
  uStack_80 = 0xfffffffffffffffe;
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_b8;
  cVar2 = FUN_18057a5b0(1);
  if (cVar2 != '\0') {
    uVar4 = FUN_18057a310();
    puStack_98 = (undefined1 *)CONCAT44(puStack_98._4_4_,0x16ef);
    FUN_18057a4b0(uVar4,1,&UNK_1807d8f40,&UNK_1807d8f68);
  }
  lVar5 = 0;
  uStack_84 = 0;
  uStack_88 = 0;
  uStack_60 = 0xf;
  uStack_68 = 0;
  uStack_78 = 0;
  FUN_180577de0(&uStack_78,&UNK_1807c90ad,0);
  puStack_98 = &uStack_78;
  iVar3 = FUN_180675a50();
  if (iVar3 == 0) {
    acStack_58[0] = '\0';
    acStack_58[1] = '\0';
    acStack_58[2] = '\0';
    acStack_58[3] = '\0';
    acStack_58[4] = '\0';
    acStack_58[5] = '\0';
    acStack_58[6] = '\0';
    acStack_58[7] = '\0';
    acStack_58[8] = '\0';
    acStack_58[9] = '\0';
    acStack_58[10] = '\0';
    acStack_58[0xb] = '\0';
    acStack_58[0xc] = '\0';
    acStack_58[0xd] = '\0';
    acStack_58[0xe] = '\0';
    acStack_58[0xf] = '\0';
    acStack_58[0x10] = '\0';
    acStack_58[0x11] = '\0';
    acStack_58[0x12] = '\0';
    acStack_58[0x13] = '\0';
    acStack_58[0x14] = '\0';
    acStack_58[0x15] = '\0';
    acStack_58[0x16] = '\0';
    acStack_58[0x17] = '\0';
    acStack_58[0x18] = '\0';
    acStack_58[0x19] = '\0';
    acStack_58[0x1a] = '\0';
    acStack_58[0x1b] = '\0';
    acStack_58[0x1c] = '\0';
    acStack_58[0x1d] = '\0';
    acStack_58[0x1e] = '\0';
    acStack_58[0x1f] = '\0';
    acStack_58[0x20] = '\0';
    acStack_58[0x21] = '\0';
    acStack_58[0x22] = '\0';
    acStack_58[0x23] = '\0';
    acStack_58[0x24] = '\0';
    acStack_58[0x25] = '\0';
    acStack_58[0x26] = '\0';
    acStack_58[0x27] = '\0';
    acStack_58[0x28] = '\0';
    acStack_58[0x29] = '\0';
    acStack_58[0x2a] = '\0';
    acStack_58[0x2b] = '\0';
    acStack_58[0x2c] = '\0';
    acStack_58[0x2d] = '\0';
    acStack_58[0x2e] = '\0';
    acStack_58[0x2f] = '\0';
    acStack_58[0x30] = '\0';
    acStack_58[0x31] = '\0';
    acStack_58[0x32] = '\0';
    acStack_58[0x33] = '\0';
    acStack_58[0x34] = '\0';
    acStack_58[0x35] = '\0';
    acStack_58[0x36] = '\0';
    acStack_58[0x37] = '\0';
    acStack_58[0x38] = '\0';
    acStack_58[0x39] = '\0';
    acStack_58[0x3a] = '\0';
    acStack_58[0x3b] = '\0';
    acStack_58[0x3c] = '\0';
    acStack_58[0x3d] = '\0';
    acStack_58[0x3e] = '\0';
    acStack_58[0x3f] = 0;
    puStack_90 = (undefined *)CONCAT44(puStack_90._4_4_,uStack_88);
    puStack_98 = (undefined1 *)CONCAT44(puStack_98._4_4_,uStack_84);
    _snprintf(acStack_58,0x3f,&UNK_1807d9030,0x7d8);
    if (acStack_58[0] != '\0') {
      lVar6 = -1;
      do {
        lVar5 = lVar6 + 1;
        lVar1 = lVar6 + 1;
        lVar6 = lVar5;
      } while (acStack_58[lVar1] != '\0');
    }
    FUN_180596e20(&uStack_78,0,acStack_58,lVar5);
    uVar4 = uStack_68;
    puVar7 = &uStack_78;
    if (0xf < uStack_60) {
      puVar7 = (undefined1 *)CONCAT71(uStack_77,uStack_78);
    }
    if ((uRam00000001808f6ae8 & 1) == 0) {
      uRam00000001808f6ae8 = uRam00000001808f6ae8 | 1;
      FUN_180602280();
      FUN_180745c88(&UNK_18075ed20);
    }
    iVar3 = FUN_180637390(0x1808f6af0,puVar7,uVar4);
    if (iVar3 == 0) goto code_r0x0001805e5bd5;
    cVar2 = FUN_18057a5b0(4);
    if (cVar2 == '\0') goto code_r0x0001805e5bd5;
    uVar4 = FUN_18057a310();
    puStack_90 = (undefined *)CONCAT44(puStack_90._4_4_,iVar3);
    puStack_98 = (undefined1 *)CONCAT44(puStack_98._4_4_,0x1700);
    puVar8 = &UNK_1807d9008;
  }
  else {
    cVar2 = FUN_18057a5b0(4);
    if (cVar2 == '\0') goto code_r0x0001805e5bd5;
    uVar4 = FUN_18057a310();
    puStack_90 = &UNK_1807d8f18;
    puStack_98 = (undefined1 *)CONCAT44(puStack_98._4_4_,0x16f4);
    puVar8 = &UNK_1807cc748;
  }
  FUN_18057a4b0(uVar4,4,puVar8,&UNK_1807d8f68);
code_r0x0001805e5bd5:
  if (0xf < uStack_60) {
    __3_YAXPEAX_Z(CONCAT71(uStack_77,uStack_78));
  }
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_b8);
  return;
}

