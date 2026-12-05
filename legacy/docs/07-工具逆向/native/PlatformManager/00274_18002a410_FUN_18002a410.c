
ulonglong FUN_18002a410(void)

{
  ulonglong uVar1;
  int iVar2;
  char *pcVar3;
  ulonglong uVar4;
  longlong lVar5;
  longlong lVar6;
  undefined1 *puVar7;
  undefined1 *puVar8;
  ulonglong *unaff_RBP;
  undefined1 auStackX_8 [32];
  
  pcVar3 = (char *)func_0x00018004b5af();
  *pcVar3 = *pcVar3 + (char)pcVar3;
  puVar8 = auStackX_8;
  do {
    uVar4 = unaff_RBP[0xe];
    *(undefined2 *)((longlong)unaff_RBP + -0x52) = 0x1ef6;
    unaff_RBP[-10] = uVar4 - 0x3200;
    *(undefined **)(puVar8 + -8) = &UNK_18002a646;
    lVar5 = FUN_180746640(uVar4 - 0x3200,0x10,0x10);
    lVar5 = -lVar5;
    puVar7 = puVar8 + lVar5;
    unaff_RBP[-9] = (longlong)puVar8 + lVar5;
    if ((*(short *)((longlong)unaff_RBP + -0x52) <= *(short *)((longlong)unaff_RBP + 0xe)) &&
       (unaff_RBP[-0xd] = (ulonglong)(unaff_RBP + 0xb), puVar7 = puVar8 + lVar5,
       0x1ec0 < *(short *)((longlong)unaff_RBP + 0xe))) {
      *(int *)(unaff_RBP + 2) = *(int *)((longlong)unaff_RBP + -4) + -2;
      *(ulonglong *)unaff_RBP[-0xd] = unaff_RBP[-9] + 0x3ab4;
      *(undefined2 *)((longlong)unaff_RBP + -0x6a) = 0x5289;
      unaff_RBP[-0xf] = (ulonglong)(unaff_RBP + 4);
      *(undefined **)(puVar8 + lVar5 + -8) = &UNK_18002a7f0;
      lVar6 = FUN_180746640();
      lVar6 = -lVar6;
      unaff_RBP[-7] = (ulonglong)(puVar8 + lVar6 + lVar5);
      unaff_RBP[-8] = unaff_RBP[-0xf] + 0x48;
      if (*(short *)((longlong)unaff_RBP + -0x6a) <= *(short *)((longlong)unaff_RBP + 0xe)) {
        *(ulonglong *)unaff_RBP[-8] = unaff_RBP[-7] + 0x4be0;
        *(ulonglong *)unaff_RBP[-9] = unaff_RBP[-10];
code_r0x00018002a456:
        do {
          uVar4 = (ulonglong)(uint)unaff_RBP[2];
          *unaff_RBP = uVar4;
          *(uint *)((longlong)unaff_RBP + -4) = (uint)unaff_RBP[2];
          unaff_RBP[-2] = uVar4 - 5;
        } while (4 < uVar4 && uVar4 - 5 != 0);
                    /* WARNING: Could not recover jumptable at 0x00018002a487. Too many branches */
                    /* WARNING: Treating indirect jump as call */
        uVar4 = (*(code *)(&UNK_18002a81c + *(int *)(&UNK_18002a81c + *unaff_RBP * 4)))
                          (*unaff_RBP,&UNK_18002a81c + *(int *)(&UNK_18002a81c + *unaff_RBP * 4));
        return uVar4;
      }
      if (0x2e8d < *(short *)((longlong)unaff_RBP + 0xe)) {
        *(int *)(unaff_RBP + 2) = *(int *)((longlong)unaff_RBP + -4) + 1;
        unaff_RBP[5] = unaff_RBP[7] + 0x5f1a;
        goto code_r0x00018002a456;
      }
      puVar7 = puVar8 + lVar6 + lVar5;
      if (0x45d7 < *(short *)((longlong)unaff_RBP + 0xe)) {
        *(short *)((longlong)unaff_RBP + 0xe) = *(short *)((longlong)unaff_RBP + 0xe) + 0x3791;
        unaff_RBP[-4] = (ulonglong)(unaff_RBP + 0xc);
        puVar7 = puVar8 + lVar6 + lVar5;
        if (*(short *)((longlong)unaff_RBP + 0xe) < 0x2893) {
          return (ulonglong)(*(int *)unaff_RBP[-4] - 0x102a);
        }
      }
    }
    while (unaff_RBP[-3] = (ulonglong)(unaff_RBP + 4), puVar8 = puVar7,
          0x442c < *(short *)((longlong)unaff_RBP + 0xe)) {
      unaff_RBP[-5] = *(longlong *)(unaff_RBP[-3] + 8) - 0x7e18;
      if (0x1f06 < *(short *)((longlong)unaff_RBP + 0xe)) {
        uVar4 = unaff_RBP[-5];
        unaff_RBP[-6] = unaff_RBP[4] - 0x12e3;
        uVar1 = unaff_RBP[-6];
        *(undefined **)(puVar7 + -0x28) = &UNK_18002a5b4;
        iVar2 = FUN_180006ea0(uVar4,uVar1);
        *(int *)(unaff_RBP + 2) = -(-4 - *(int *)((longlong)unaff_RBP + -4));
        *(int *)(unaff_RBP + 0xc) = iVar2 + 0x102a;
        goto code_r0x00018002a456;
      }
    }
  } while( true );
}

