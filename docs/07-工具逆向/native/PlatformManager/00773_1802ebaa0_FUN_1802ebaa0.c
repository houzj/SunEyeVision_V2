
void FUN_1802ebaa0(undefined8 param_1,undefined8 param_2,undefined8 param_3,longlong param_4)

{
  undefined8 uVar1;
  int iVar2;
  longlong lVar3;
  undefined1 *puVar4;
  undefined1 *puVar5;
  longlong unaff_RBP;
  
  func_0x000180392cdc();
  func_0x0001802eb994();
  LOCK();
  *(undefined8 *)(param_4 + 0x19) = param_3;
  UNLOCK();
  puVar4 = (undefined1 *)register0x00000020;
  do {
    while( true ) {
      while (*(int *)(unaff_RBP + -0x38) = *(int *)(unaff_RBP + -0x30),
            *(int *)(unaff_RBP + -0x30) == 0) {
        do {
          do {
            *(longlong *)(unaff_RBP + -0x48) = unaff_RBP + -8;
          } while (0x44e2 < *(short *)(unaff_RBP + -0x32));
          *(int *)(unaff_RBP + -0x30) = -(-2 - *(int *)(unaff_RBP + -0x38));
          *(short *)(unaff_RBP + -0x32) = *(short *)(unaff_RBP + -0x32) + 0x49f5;
          *(longlong *)(unaff_RBP + -0x50) = **(longlong **)(unaff_RBP + -0x48) + -0x471b;
        } while (*(short *)(unaff_RBP + -0x32) < 0xb43);
        uVar1 = *(undefined8 *)(unaff_RBP + -0x50);
        *(undefined2 *)(unaff_RBP + -0x52) = 0x217e;
        *(undefined8 *)(unaff_RBP + -0x60) = uVar1;
        *(undefined **)(puVar4 + -8) = &UNK_1802ebb8d;
        lVar3 = FUN_180746640(uVar1,0x10,0x10);
        lVar3 = -lVar3;
        puVar5 = puVar4 + lVar3;
        *(undefined8 *)(puVar4 + lVar3) = *(undefined8 *)(unaff_RBP + -0x60);
        *(undefined8 *)(unaff_RBP + -0x68) = *(undefined8 *)(puVar4 + lVar3);
        if (*(short *)(unaff_RBP + -0x32) < *(short *)(unaff_RBP + -0x52))
        goto code_r0x0001802ebbe3;
        *(longlong *)(unaff_RBP + -0x18) = *(longlong *)(unaff_RBP + -0x68) + 0x2efd;
        puVar4 = puVar4 + lVar3;
      }
      iVar2 = *(int *)(unaff_RBP + -0x38) + -1;
      *(int *)(unaff_RBP + -0x3c) = iVar2;
      if (iVar2 != 0) break;
      *(bool *)(unaff_RBP + -0x20) =
           (ushort)(*(short *)(unaff_RBP + -0x1d) - 0x121U) <
           (ushort)(*(short *)(unaff_RBP + -0x14) + 0xcd20U);
    }
    iVar2 = *(int *)(unaff_RBP + -0x38) + -2;
    *(int *)(unaff_RBP + -0x40) = iVar2;
    puVar5 = puVar4;
  } while (iVar2 != 0);
code_r0x0001802ebbe3:
  do {
  } while (0x77ae < *(short *)(unaff_RBP + -0x32));
  lVar3 = *(longlong *)(unaff_RBP + -0x18);
  *(undefined **)(puVar5 + -0x28) = &UNK_1802ebc6d;
  func_0x000180745f26(lVar3 + -0x2efd);
  return;
}

