
void FUN_180745e84(undefined4 param_1)

{
  code *pcVar1;
  int iVar2;
  undefined1 *puVar3;
  undefined1 auStack_28 [8];
  undefined1 auStack_20 [32];
  
  puVar3 = auStack_28;
  iVar2 = func_0x00018074699a(0x17);
  if (iVar2 != 0) {
    pcVar1 = (code *)swi(0x29);
    (*pcVar1)(param_1);
    puVar3 = auStack_20;
  }
  *(undefined **)(puVar3 + -8) = &UNK_180745eae;
  func_0x00018074673c(0x180878c60);
  uRam0000000180878bd0 = *(undefined8 *)(puVar3 + 0x28);
  puRam0000000180878cf8 = puVar3 + 0x30;
  uRam0000000180878bc0 = 0xc0000409;
  uRam0000000180878bc4 = 1;
  uRam0000000180878bd8 = 1;
  uRam0000000180878be0 = (ulonglong)*(uint *)(puVar3 + 0x30);
  *(undefined **)(puVar3 + -8) = &UNK_180745f1a;
  uRam0000000180878d58 = uRam0000000180878bd0;
  FUN_180745d50(&UNK_1807c53a8);
  return;
}

