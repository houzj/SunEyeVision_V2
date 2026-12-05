
ulonglong FUN_1804e8a00(longlong param_1)

{
  ulonglong uVar1;
  longlong lVar2;
  longlong lVar3;
  longlong lVar4;
  longlong unaff_RBP;
  undefined *puStack_8;
  
  puStack_8 = &UNK_1804e8a0f;
  lVar4 = func_0x00018053ef31();
  *(longlong *)(param_1 + 0x11) = *(longlong *)(param_1 + 0x11) + lVar4;
  *(longlong *)(unaff_RBP + 0x198) = unaff_RBP + 0x3e0;
  if (*(short *)(unaff_RBP + 0x25c) < 0xf7d) {
    if (*(short *)(unaff_RBP + 0x25c) < 0x7e00) {
      lVar4 = *(longlong *)(*(longlong *)(unaff_RBP + 0x410) + -0x209c);
      *(int *)(unaff_RBP + 0x260) = *(int *)(unaff_RBP + 0x24c) + 0x18;
      *(longlong *)(unaff_RBP + 800) = lVar4 + 0x4ee0;
    }
    else {
      *(undefined2 *)(unaff_RBP + 0x16) = 0x1422;
      *(longlong *)(unaff_RBP + 8) = unaff_RBP + 0x270;
      *(undefined4 *)(unaff_RBP + 4) = 0;
      puStack_8 = &UNK_1804e7f7c;
      lVar4 = FUN_180746640();
      lVar4 = -lVar4;
      *(short *)(unaff_RBP + 0x25e) = *(short *)(unaff_RBP + 0x25e) + 0x5700;
      *(int *)(unaff_RBP + 0x260) =
           *(int *)(unaff_RBP + 4) -
           ((*(int *)(unaff_RBP + 4) - *(int *)(unaff_RBP + 0x24c)) +
           *(int *)(unaff_RBP + 4) + -0x23);
      *(longlong *)(unaff_RBP + -8) = (longlong)&stack0x00000000 + lVar4;
      *(longlong *)(unaff_RBP + -0x10) = *(longlong *)(unaff_RBP + 8) + 0x1d8;
      if (*(short *)(unaff_RBP + 0x25e) < *(short *)(unaff_RBP + 0x16)) {
        **(longlong **)(unaff_RBP + -0x10) = *(longlong *)(unaff_RBP + -8) + 0x52b4;
        *(undefined8 *)(unaff_RBP + -0x70) = 0;
        *(undefined8 *)(unaff_RBP + -0x78) = 0x10;
        *(undefined **)((longlong)&puStack_8 + lVar4) = &UNK_1804e8645;
        lVar2 = FUN_180746640();
        lVar2 = -lVar2;
        *(undefined1 **)(unaff_RBP + 0x3a0) = &stack0x000055e6 + lVar2 + lVar4;
        *(undefined **)((longlong)&puStack_8 + lVar2 + lVar4) = &UNK_1804e8661;
        lVar3 = FUN_180746640();
        *(undefined1 **)(unaff_RBP + 0x2d0) =
             &stack0x00000000 +
             (((lVar2 + lVar4) - lVar3) - (*(longlong *)(unaff_RBP + -0x70) + -0x308c));
      }
      else {
        *(undefined8 *)(unaff_RBP + 0xa0) = *(undefined8 *)(unaff_RBP + 800);
        if (*(short *)(unaff_RBP + 0x25c) < 0x9b0) {
          *(longlong *)(unaff_RBP + 0x28) = unaff_RBP + 0x270;
          if (0x2321 < *(short *)(unaff_RBP + 0x25c)) {
            do {
              *(short *)(unaff_RBP + 600) = *(short *)(unaff_RBP + 600) + 0x18fb;
            } while (0x434e < *(short *)(unaff_RBP + 600));
            return (ulonglong)*(uint *)(*(longlong *)(unaff_RBP + 0x288) + -0x5200);
          }
          lVar4 = *(longlong *)(*(longlong *)(*(longlong *)(unaff_RBP + 0x28) + 0x148) + -0x2a85);
          *(int *)(unaff_RBP + 0x260) = -(-0x1b - *(int *)(unaff_RBP + 0x24c));
          *(longlong *)(unaff_RBP + 0x360) = lVar4 + 0x7ef0;
        }
        else {
          *(int *)(unaff_RBP + 0x260) = *(int *)(unaff_RBP + 0x24c) + -0xc;
          *(longlong *)(unaff_RBP + 0x3e0) = *(longlong *)(unaff_RBP + 0xa0) + -0x3a74;
        }
      }
    }
  }
  else {
    *(longlong *)(unaff_RBP + 0x278) = **(longlong **)(unaff_RBP + 0x198) + 0x2a21;
    *(int *)(unaff_RBP + 0x260) = *(int *)(unaff_RBP + 0x24c) + -0x10;
    *(int *)(unaff_RBP + 0x2c8) = *(int *)(*(longlong *)(unaff_RBP + 0x2d0) + -0x308c) + 0x594a;
    *(longlong *)(unaff_RBP + 0x318) = *(longlong *)(unaff_RBP + 0x448) + -0x2d37;
  }
  do {
    uVar1 = (ulonglong)*(uint *)(unaff_RBP + 0x260);
    *(ulonglong *)(unaff_RBP + 0x250) = uVar1;
    *(uint *)(unaff_RBP + 0x24c) = *(uint *)(unaff_RBP + 0x260);
    *(ulonglong *)(unaff_RBP + 0x240) = uVar1 - 0x29;
  } while (0x28 < uVar1 && uVar1 - 0x29 != 0);
                    /* WARNING: Could not recover jumptable at 0x0001804e6b71. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  uVar1 = (*(code *)(&UNK_1804e8954 +
                    *(int *)(&UNK_1804e8954 + *(longlong *)(unaff_RBP + 0x250) * 4)))
                    (*(longlong *)(unaff_RBP + 0x250),
                     &UNK_1804e8954 +
                     *(int *)(&UNK_1804e8954 + *(longlong *)(unaff_RBP + 0x250) * 4));
  return uVar1;
}

