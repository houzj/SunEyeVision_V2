
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180746510(ulonglong param_1,longlong param_2,uint *param_3)

{
  code *pcVar1;
  int iVar2;
  longlong lVar3;
  undefined1 *puVar4;
  ulonglong uVar5;
  undefined1 auStack_38 [8];
  undefined1 auStack_30 [40];
  
  uVar5 = param_1;
  if ((*param_3 & 4) != 0) {
    uVar5 = (longlong)(int)param_3[1] + param_1 & (longlong)(int)-param_3[2];
  }
  lVar3 = (ulonglong)*(uint *)(*(longlong *)(param_2 + 0x10) + 8) + *(longlong *)(param_2 + 8);
  if ((*(byte *)(lVar3 + 3) & 0xf) != 0) {
    param_1 = param_1 + (longlong)(int)(*(byte *)(lVar3 + 3) & 0xfffffff0);
  }
  param_1 = param_1 ^ *(ulonglong *)((longlong)(int)(*param_3 & 0xfffffff8) + uVar5);
  if ((param_1 == _DAT_1808559e0) && ((short)(param_1 >> 0x30) == 0)) {
    return;
  }
  puVar4 = auStack_38;
  iVar2 = func_0x00018074699a(0x17);
  if (iVar2 != 0) {
    pcVar1 = (code *)swi(0x29);
    (*pcVar1)(2);
    puVar4 = auStack_30;
  }
  *(undefined **)(puVar4 + -8) = &UNK_180745dc6;
  func_0x000180746742(0x180878c60);
  uRam0000000180878bd0 = *(undefined8 *)(puVar4 + 0x38);
  puRam0000000180878cf8 = puVar4 + 0x40;
  uRam0000000180878ce0 = *(undefined8 *)(puVar4 + 0x40);
  uRam0000000180878bc0 = 0xc0000409;
  uRam0000000180878bc4 = 1;
  uRam0000000180878bd8 = 1;
  uRam0000000180878be0 = 2;
  *(ulonglong *)(puVar4 + 0x20) = _DAT_1808559e0;
  *(undefined8 *)(puVar4 + 0x28) = uRam00000001808559e8;
  *(undefined **)(puVar4 + -8) = &UNK_180745e68;
  uRam0000000180878d58 = uRam0000000180878bd0;
  FUN_180745d50(&UNK_1807c53a8);
  return;
}

