
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180152ec4(void)

{
  int iVar1;
  undefined4 *puVar2;
  undefined8 *puVar3;
  undefined1 auStack_1f8 [32];
  undefined1 auStack_1d8 [32];
  undefined1 auStack_1b8 [416];
  ulonglong uStack_18;
  
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_1f8;
  iVar1 = WSAStartup(0x202,auStack_1b8);
  if (iVar1 != 0) {
    FUN_180149034(iVar1,&UNK_1807c4e68);
  }
  puVar2 = (undefined4 *)FUN_1801484d0(auStack_1d8,&UNK_1807c4e60,0);
  uRam000000018085df30 = *puVar2;
  uRam000000018085df34 = puVar2[1];
  uRam000000018085df38 = puVar2[2];
  uRam000000018085df3c = puVar2[3];
  puVar3 = (undefined8 *)FUN_18014852c(auStack_1d8,&UNK_1807c4e5c,0);
  uRam000000018085df10 = *puVar3;
  uRam000000018085df18 = puVar3[1];
  uRam000000018085df20 = puVar3[2];
  uRam000000018085df28 = *(undefined4 *)(puVar3 + 3);
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_1f8);
  return;
}

