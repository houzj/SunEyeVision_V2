
/* WARNING: Instruction at (ram,0x0001802a0ba1) overlaps instruction at (ram,0x0001802a0b9d)
    */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

ulonglong FUN_1802a0b80(longlong param_1,ulonglong param_2,undefined8 param_3,ulonglong param_4)

{
  undefined8 uVar1;
  longlong lVar2;
  undefined1 auVar3 [16];
  undefined1 auVar4 [16];
  undefined4 uVar5;
  undefined1 *puVar6;
  int iVar7;
  longlong lVar8;
  longlong lVar9;
  longlong lVar10;
  ulonglong uVar11;
  int *piVar12;
  undefined1 unaff_BL;
  undefined7 unaff_00000019;
  undefined8 *puVar13;
  undefined1 *puVar14;
  undefined1 *puVar15;
  ulonglong *puVar16;
  longlong *plVar17;
  undefined8 *unaff_RBP;
  longlong unaff_R13;
  ulonglong unaff_R14;
  longlong unaff_R15;
  ulonglong auStack_18 [2];
  
  uVar11 = func_0x000180363f72();
  puVar16 = (ulonglong *)&stack0xfffffffffffffff8;
  while( true ) {
    auVar3._8_8_ = 0;
    auVar3._0_8_ = param_2;
    auVar4._8_8_ = param_2;
    auVar4._0_8_ = uVar11;
    piVar12 = SUB168(auVar4 / auVar3,0);
    puVar16[-1] = unaff_R15;
    if (unaff_R13 == -0xbe) break;
    *puVar16 = (ulonglong)piVar12;
    unaff_R13 = unaff_R13 + 0x2a7c;
    puVar16[-1] = unaff_R13;
    LOCK();
    puVar13 = (undefined8 *)((param_4 | 0x57ba) + 0x19);
    uVar1 = *puVar13;
    *puVar13 = param_3;
    UNLOCK();
    uVar11 = *(ulonglong *)(unaff_R15 + 0x1f);
    *(ulonglong **)((longlong)unaff_RBP + 0x15) = puVar16 + -1;
    uVar11 = unaff_R14 ^ uVar11 ^ *(ulonglong *)(unaff_R15 + 0x1f);
    param_2 = *(ulonglong *)(CONCAT71(unaff_00000019,unaff_BL) + 0x13);
    *(ulonglong **)((longlong)unaff_RBP + 0x15) = puVar16 + -1;
    if (uVar11 != 0) {
      *(longlong *)(param_1 + 0x10) = *(longlong *)(param_1 + 0x10) + (longlong)piVar12;
      puVar16[-1] = (ulonglong)&UNK_1802a0c19;
      func_0x0001802a0b19();
      *puVar16 = uVar11;
      do {
                    /* WARNING: Do nothing block with infinite loop */
      } while( true );
    }
    uVar11 = (ulonglong)(uint)(SUB164(auVar4 / auVar3,0) + *piVar12);
    *(char *)(param_1 + 0x55) = *(char *)(param_1 + 0x55) + (char)(param_1 + -1);
    unaff_R14 = 0;
    param_1 = param_1 + -1;
    puVar16 = puVar16 + -1;
    param_3 = uVar1;
  }
  plVar17 = (longlong *)*unaff_RBP;
  puVar13 = unaff_RBP + 1;
  do {
    *(short *)(plVar17 + 0x27) = (short)plVar17[0x27] + 0x5764;
    *(int *)((longlong)plVar17 + -0x5c) = *(int *)((longlong)plVar17 + 0x124) + -0xe;
    *(int *)((longlong)plVar17 + 0x4c) =
         *(int *)((longlong)plVar17 + 0x214) + (int)param_1 + -0x4967;
    plVar17[10] = plVar17[0x45];
    puVar15 = (undefined1 *)puVar13;
    if ((short)plVar17[0x27] < (short)piVar12) {
      *(undefined4 *)(plVar17 + 0x28) = *(undefined4 *)((longlong)plVar17 + -0x5c);
      if ((short)plVar17[0x27] < 0x7a5d) {
        lVar10 = plVar17[10];
        *(undefined4 *)(lVar10 + -0x6975) = *(undefined4 *)((longlong)plVar17 + 0x4c);
        *(undefined4 *)(plVar17 + 9) = *(undefined4 *)(lVar10 + -0x6975);
        if ((short)plVar17[0x27] < 0x3b45) {
          *(int *)(plVar17 + 0x44) = -(-0x1fe2 - (int)plVar17[9]);
          goto code_r0x00018029f7f7;
        }
        plVar17[-5] = (longlong)(plVar17 + 0x3b);
        if (0x2230 < *(short *)((longlong)plVar17 + 0x13e)) {
          lVar10 = *(longlong *)plVar17[-5];
          *(int *)(plVar17 + 0x28) = *(int *)((longlong)plVar17 + 0x124) + 0xd;
          *(int *)(plVar17 + 0x3c) =
               -(-0x55a6 - (*(int *)(plVar17[0x3a] + -0x60a4) + *(int *)(lVar10 + -0x7ea8)));
          goto code_r0x00018029f7f7;
        }
      }
      else {
        *(short *)(plVar17 + 0x27) = (short)plVar17[0x27] + 0x3e39;
        plVar17[-0xf] = (longlong)(plVar17 + 0x2a);
        if ((short)plVar17[0x27] < 0x601b) {
          *(int *)(plVar17 + 0x28) = *(int *)((longlong)plVar17 + 0x124) + -6;
          *(int *)(plVar17[0x3b] + -0x7ea8) = *(int *)(plVar17[-0xf] + 0xf8) + -0x75a7;
          goto code_r0x00018029f7f7;
        }
      }
code_r0x00018029fe87:
      *(int *)(plVar17 + 0x28) = *(int *)((longlong)plVar17 + 0x124) + 0xd;
      plVar17[8] = (longlong)(plVar17 + 0x35);
      if (*(short *)((longlong)plVar17 + 0x136) < 0x24df) {
        *(short *)((longlong)plVar17 + 0x136) = *(short *)((longlong)plVar17 + 0x136) + 0x36e1;
        lVar10 = *(longlong *)plVar17[8];
        plVar17[-8] = plVar17[0x37];
        plVar17[-9] = lVar10 + -0x68c7;
        puVar15 = (undefined1 *)puVar13;
        if (*(short *)((longlong)plVar17 + 0x136) < 0x1702) {
          *(longlong *)(plVar17[-8] + -0x6542) = plVar17[-9];
          if (*(short *)((longlong)plVar17 + 0x136) < 0x2b5a) goto code_r0x00018029f7f7;
          plVar17[0x1d] = (longlong)plVar17 + 0x1b4;
          if (0x46 < *(short *)((longlong)plVar17 + 0x136)) {
            iVar7 = *(int *)plVar17[0x1d];
            lVar10 = plVar17[0x45];
            *(int *)(plVar17 + 0x28) = -(-6 - *(int *)((longlong)plVar17 + 0x124));
            *(int *)(lVar10 + -0x6975) = iVar7 + -0x51c5;
            *(int *)((longlong)plVar17 + 500) = *(int *)(lVar10 + -0x6975) + 0x79fe;
            goto code_r0x00018029f7f7;
          }
        }
        while( true ) {
          plVar17[0x12] = (longlong)plVar17 + 500;
          puVar14 = puVar15;
          if (0x5786 < *(short *)((longlong)plVar17 + 0x136)) goto code_r0x0001802a027c;
          *(undefined4 *)((longlong)plVar17 + 0x74) = *(undefined4 *)plVar17[0x12];
          if (*(short *)((longlong)plVar17 + 0x136) < 0x552a) break;
          *(undefined2 *)((longlong)plVar17 + 0x16) = 0x293f;
          plVar17[1] = (longlong)(plVar17 + 0x2a);
          *(undefined **)(puVar15 + -8) = &UNK_1802a007c;
          lVar10 = FUN_180746640(plVar17 + 0x2a,0x10,0x10);
          lVar10 = -lVar10;
          puVar14 = puVar15 + lVar10;
          puVar13 = (undefined8 *)(puVar15 + lVar10);
          *plVar17 = (longlong)puVar15 + lVar10;
          plVar17[-1] = plVar17[1] + 0x80;
          if (*(short *)((longlong)plVar17 + 0x136) < *(short *)((longlong)plVar17 + 0x16)) {
            plVar17[0x22] = plVar17[-1];
            plVar17[0x21] = *plVar17 + 0x60a4;
            puVar13 = (undefined8 *)(puVar15 + lVar10);
            if (0x54de < *(short *)((longlong)plVar17 + 0x136)) goto code_r0x00018029fe87;
            *(longlong *)plVar17[0x22] = plVar17[0x21];
            *(int *)(plVar17 + 0x28) = *(int *)((longlong)plVar17 + 0x124) + -0xc;
            plVar17[0x20] = 0;
            *(undefined **)(puVar15 + lVar10 + -8) = &UNK_18029f878;
            lVar8 = FUN_180746640();
            plVar17[0x3b] = (longlong)(puVar15 + ((lVar10 - lVar8) - (plVar17[0x20] + -0x7ea8)));
            goto code_r0x00018029f7f7;
          }
          plVar17[-2] = (longlong)(plVar17 + 0x3a);
          if (0x504a < *(short *)((longlong)plVar17 + 0x136)) goto code_r0x00018029fe87;
          lVar8 = *(longlong *)plVar17[-2];
          *(int *)(plVar17 + 0x28) = *(int *)((longlong)plVar17 + 0x124) + -7;
          plVar17[-10] = lVar8 + -0x60a4;
          puVar6 = puVar15 + lVar10;
          if (0x280f < *(short *)((longlong)plVar17 + 0x136)) goto code_r0x00018029fc2f;
          *(short *)((longlong)plVar17 + 0x136) = *(short *)((longlong)plVar17 + 0x136) + 0x2476;
          *(undefined4 *)plVar17[-10] = 0;
          if (0x1139 < *(short *)((longlong)plVar17 + 0x136)) goto code_r0x00018029f7f7;
          *(short *)(plVar17 + 0x27) = (short)plVar17[0x27] + 0x67ad;
          *(int *)(plVar17 + 0x28) = *(int *)((longlong)plVar17 + 0x124) + 2;
          plVar17[7] = plVar17[0x46] + -0x1f9c;
          if ((short)plVar17[0x27] < 0x6e13) {
            lVar8 = plVar17[0x4a];
            lVar9 = plVar17[7];
            plVar17[6] = plVar17[0x3b] + -0x7ea8;
            lVar2 = plVar17[6];
            *(undefined **)(puVar15 + lVar10 + -0x28) = &UNK_18029ff41;
            iVar7 = FUN_180447d70(0xe,lVar8 + -0x1b82,lVar9,lVar2);
            *(int *)((longlong)plVar17 + 0x214) = iVar7 + 0x4967;
            goto code_r0x00018029f7f7;
          }
          while( true ) {
            *(short *)((longlong)plVar17 + 0x136) =
                 -(-0x1722 - *(short *)((longlong)plVar17 + 0x136));
            plVar17[-4] = (longlong)(plVar17 + 0x33);
            if (0xffc < *(short *)((longlong)plVar17 + 0x136)) {
              plVar17[0xc] = plVar17[-4];
              if (*(short *)((longlong)plVar17 + 0x136) < 0x7313) {
                lVar10 = *(longlong *)plVar17[0xc];
                *(int *)(plVar17 + 0x28) = -(-1 - *(int *)((longlong)plVar17 + 0x124));
                uVar5 = _UNK_1807c4eb0;
                lVar8 = plVar17[0x4a];
                uVar1 = *(undefined8 *)(lVar10 + -0x4148);
                plVar17[0xb] = plVar17[0x3b] + -0x7ea8;
                lVar10 = plVar17[0xb];
                *(undefined **)(puVar14 + -0x28) = &UNK_18029fe03;
                iVar7 = FUN_180447d70(uVar5,lVar8 + -0x1b82,uVar1,lVar10);
                *(int *)((longlong)plVar17 + 0x1b4) = -(-0x51c5 - iVar7);
                goto code_r0x00018029f7f7;
              }
              if (*(short *)((longlong)plVar17 + 0x136) < 0x4f47) goto code_r0x00018029fd06;
              *(undefined2 *)((longlong)plVar17 + -0x7a) = 0x1b1f;
              *(undefined **)(puVar14 + -8) = &UNK_1802a07f6;
              lVar10 = FUN_180746640();
              lVar10 = -lVar10;
              plVar17[0x1c] = (longlong)puVar14 + lVar10;
              if (*(short *)((longlong)plVar17 + 0x136) < *(short *)((longlong)plVar17 + -0x7a)) {
                *(int *)((longlong)plVar17 + 0xac) = (int)plVar17[0x30] + -0x6d0f;
                puVar15 = puVar14 + lVar10;
                if ((short)plVar17[0x27] < 0x3f3d) goto code_r0x00018029fa53;
                *(int *)(plVar17 + 0x28) = *(int *)((longlong)plVar17 + 0x124) + 6;
                *(undefined4 *)(plVar17[0x3a] + -0x60a4) = *(undefined4 *)((longlong)plVar17 + 0xac)
                ;
                goto code_r0x00018029f7f7;
              }
              plVar17[0x37] = plVar17[0x1c] + 0x6542;
              *(undefined2 *)((longlong)plVar17 + 0xde) = 0x49b7;
              *(undefined2 *)((longlong)plVar17 + 0xdc) = 0;
              plVar17[0x1a] = (longlong)(plVar17 + 0x2a);
              *(undefined **)(puVar14 + lVar10 + -8) = &UNK_18029f9df;
              lVar8 = FUN_180746640();
              lVar8 = -lVar8;
              puVar13 = (undefined8 *)(puVar14 + lVar8 + lVar10);
              puVar15 = puVar14 + lVar8 + lVar10;
              *(short *)((longlong)plVar17 + 0x136) =
                   *(short *)((longlong)plVar17 + 0xdc) -
                   ((*(short *)((longlong)plVar17 + 0xdc) - *(short *)((longlong)plVar17 + 0x136)) +
                   *(short *)((longlong)plVar17 + 0xdc) + -0x5bec);
              plVar17[0x19] = (longlong)(puVar14 + lVar8 + lVar10);
              plVar17[0x18] = plVar17[0x1a] + 0x48;
              if (*(short *)((longlong)plVar17 + 0x136) < *(short *)((longlong)plVar17 + 0xde)) {
                *(longlong *)plVar17[0x18] = plVar17[0x19] + 0x4148;
                plVar17[0x10] = 0;
                *(undefined **)(puVar14 + lVar8 + lVar10 + -8) = &UNK_18029fca2;
                lVar9 = FUN_180746640();
                *(int *)(plVar17 + 0x28) = *(int *)((longlong)plVar17 + 0x124) + 0x15;
                plVar17[0x45] =
                     (longlong)(puVar14 + (((lVar8 + lVar10) - lVar9) - (plVar17[0x10] + -0x6975)));
                goto code_r0x00018029f7f7;
              }
              *(int *)((longlong)plVar17 + -0x2c) = *(int *)((longlong)plVar17 + 0x124) + -10;
              plVar17[-7] = plVar17[0x33];
              if ((short)plVar17[0x27] < 0x164f) goto code_r0x00018029fd06;
              *(undefined4 *)(plVar17 + 0x28) = *(undefined4 *)((longlong)plVar17 + -0x2c);
              if (0x855 < (short)plVar17[0x27]) {
                plVar17[0x3f] = *(longlong *)(plVar17[-7] + -0x4148) + 0x36f6;
                goto code_r0x00018029f7f7;
              }
              *(short *)((longlong)plVar17 + 0x13e) = *(short *)((longlong)plVar17 + 0x13e) + 0x5f29
              ;
              *(int *)((longlong)plVar17 + 0x9c) = (int)plVar17[0x3c] + -0x55a6;
              if (*(short *)((longlong)plVar17 + 0x13e) < 0x14bc) {
                plVar17[0x14] = (longlong)(plVar17 + 0x2a);
                if (0x798e < *(short *)((longlong)plVar17 + 0x13e)) goto code_r0x00018029fe87;
                lVar10 = *(longlong *)(plVar17[0x14] + 0x80);
                *(int *)(plVar17 + 0x28) = *(int *)((longlong)plVar17 + 0x124) + -1;
                *(undefined4 *)(lVar10 + -0x60a4) = *(undefined4 *)((longlong)plVar17 + 0x9c);
              }
              else {
                *(short *)((longlong)plVar17 + 0x134) =
                     -(-0x7fd7 - *(short *)((longlong)plVar17 + 0x134));
                plVar17[-0xe] = (longlong)(plVar17 + 0x2a);
                if (0x232e < *(short *)((longlong)plVar17 + 0x134)) goto code_r0x0001802a0a75;
                lVar10 = *(longlong *)(plVar17[-0xe] + 0x88);
                *(int *)(plVar17 + 0x28) = *(int *)((longlong)plVar17 + 0x124) + 3;
                *(undefined4 *)(lVar10 + -0x7ea8) = 0;
              }
              goto code_r0x00018029f7f7;
            }
code_r0x0001802a027c:
            puVar6 = puVar14;
            if (*(short *)((longlong)plVar17 + 0x13c) < 0x5a53) break;
code_r0x00018029fc2f:
            puVar14 = puVar6;
            if (*(short *)((longlong)plVar17 + 0x13c) < 0x3e7a) {
              return (ulonglong)*(uint *)(plVar17[0x45] + -0x6975);
            }
            plVar17[-0xb] = (longlong)(plVar17 + 0x2a);
            if (0x6ef < (short)plVar17[0x27]) {
              lVar10 = *(longlong *)(plVar17[-0xb] + 0xb0);
              *(int *)(plVar17 + 0x28) = *(int *)((longlong)plVar17 + 0x124) + 6;
              plVar17[0x46] = plVar17[0x3f] + (lVar10 + -0x5530) * 0xbe + -0x175a;
              goto code_r0x00018029f7f7;
            }
          }
          plVar17[0x17] = (longlong)(plVar17 + 0x2a);
          puVar15 = puVar14;
          if (*(short *)((longlong)plVar17 + 0x13c) < 0x5cb2) {
            **(undefined4 **)(plVar17[0x37] + -0x6542) =
                 *(undefined4 *)(*(longlong *)(plVar17[0x17] + 0x80) + -0x60a4);
            *(int *)(plVar17 + 0x28) = *(int *)((longlong)plVar17 + 0x124) + -0x10;
            goto code_r0x00018029f7f7;
          }
        }
        if (*(int *)((longlong)plVar17 + 0x74) == 0x79fe) goto code_r0x00018029fd06;
        *(undefined4 *)(plVar17 + 0x28) = 0x19;
        *(undefined2 *)((longlong)plVar17 + 0x134) = 0x6dc2;
        goto code_r0x00018029f7f7;
      }
code_r0x00018029fd06:
      *(undefined2 *)(plVar17 + 0x27) = 0x74c0;
      *(undefined4 *)(plVar17 + 0x28) = 0xf;
      goto code_r0x00018029f7f7;
    }
code_r0x00018029fa53:
    do {
    } while (*(short *)((longlong)plVar17 + 0x136) < 0x1178);
    *(int *)(plVar17 + 0x28) = *(int *)((longlong)plVar17 + 0x124) + 0x1b;
    plVar17[5] = (longlong)(plVar17 + 0x37);
    if (*(short *)((longlong)plVar17 + 0x136) < 0x6ecc) {
      *(int *)((longlong)plVar17 + 0x164) = **(int **)(*(longlong *)plVar17[5] + -0x6542) + 0x4167;
      goto code_r0x00018029f7f7;
    }
    plVar17[0x16] = (longlong)(plVar17 + 0x3b);
    if (0x139a < (short)plVar17[0x27]) {
      lVar10 = *(longlong *)plVar17[0x16];
      *(int *)(plVar17 + 0x28) = *(int *)((longlong)plVar17 + 0x124) + -0xf;
      *(int *)(plVar17 + 0x30) =
           -((-*(int *)(lVar10 + -0x7ea8) - *(int *)(plVar17[0x3a] + -0x60a4)) + -0x6d0f);
code_r0x00018029f7f7:
      do {
        uVar11 = (ulonglong)*(uint *)(plVar17 + 0x28);
        plVar17[0x25] = uVar11;
        *(uint *)((longlong)plVar17 + 0x124) = *(uint *)(plVar17 + 0x28);
        plVar17[0x23] = uVar11 - 0x1d;
      } while (0x1c < uVar11 && uVar11 - 0x1d != 0);
                    /* WARNING: Could not recover jumptable at 0x00018029f837. Too many branches */
                    /* WARNING: Treating indirect jump as call */
      uVar11 = (*(code *)(&UNK_1802a0b04 + *(int *)(&UNK_1802a0b04 + plVar17[0x25] * 4)))
                         (plVar17[0x25],
                          &UNK_1802a0b04 + *(int *)(&UNK_1802a0b04 + plVar17[0x25] * 4));
      return uVar11;
    }
code_r0x0001802a0a75:
    piVar12 = (int *)0x3019;
    param_1 = 0;
    puVar13 = (undefined8 *)puVar15;
  } while( true );
}

