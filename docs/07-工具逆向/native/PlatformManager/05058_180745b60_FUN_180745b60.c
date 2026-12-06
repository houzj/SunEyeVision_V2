
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180745b60(longlong param_1)

{
  code *pcVar1;
  int iVar2;
  undefined1 *puVar3;
  undefined1 auStack_38 [8];
  undefined1 auStack_30 [48];
  
  if ((param_1 == _DAT_1808559e0) && ((short)((ulonglong)param_1 >> 0x30) == 0)) {
    return;
  }
  puVar3 = auStack_38;
  iVar2 = func_0x00018074699a(0x17);
  if (iVar2 != 0) {
    pcVar1 = (code *)swi(0x29);
    (*pcVar1)(2);
    puVar3 = auStack_30;
  }
  *(undefined **)(puVar3 + -8) = &UNK_180745dc6;
  func_0x000180746742(0x180878c60);
  uRam0000000180878bd0 = *(undefined8 *)(puVar3 + 0x38);
  puRam0000000180878cf8 = puVar3 + 0x40;
  uRam0000000180878ce0 = *(undefined8 *)(puVar3 + 0x40);
  uRam0000000180878bc0 = 0xc0000409;
  uRam0000000180878bc4 = 1;
  uRam0000000180878bd8 = 1;
  uRam0000000180878be0 = 2;
  *(longlong *)(puVar3 + 0x20) = _DAT_1808559e0;
  *(undefined8 *)(puVar3 + 0x28) = uRam00000001808559e8;
  *(undefined **)(puVar3 + -8) = &UNK_180745e68;
  uRam0000000180878d58 = uRam0000000180878bd0;
  FUN_180745d50(&UNK_1807c53a8);
  return;
}

