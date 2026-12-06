
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18044cab0(longlong param_1,undefined8 param_2,ulonglong param_3,longlong param_4)

{
  short sVar1;
  int iVar2;
  ulonglong uVar3;
  int *piVar4;
  longlong lVar5;
  longlong lVar6;
  longlong lVar7;
  undefined8 uVar8;
  undefined8 *puVar9;
  undefined1 *puVar10;
  undefined1 *puVar11;
  ulonglong unaff_RBP;
  ulonglong uVar12;
  longlong unaff_RSI;
  ulonglong uVar13;
  ulonglong unaff_R14;
  longlong unaff_R15;
  undefined *puStack_20;
  
  func_0x0001804c04ee();
  LOCK();
  uVar13 = *(ulonglong *)(param_4 + 0x19);
  *(ulonglong *)(param_4 + 0x19) = param_3;
  UNLOCK();
  *(undefined1 **)(unaff_RBP + 0x15) = &stack0xfffffffffffffff0;
  uVar12 = unaff_RBP & 0x5016;
  func_0x00018044ca3f();
  uVar3 = *(ulonglong *)(unaff_R15 + 0x1f);
  uVar13 = ~uVar13;
  *(undefined1 **)(uVar12 + 0x15) = &stack0xfffffffffffffff0;
  param_1 = param_1 + -5;
  lVar5 = func_0x00018044c9d8();
  puVar10 = &stack0xffffffffffffffe8;
  if (unaff_RSI == *(longlong *)(uVar13 + 0x2f)) {
    *(longlong *)(param_1 + 0x11) = *(longlong *)(param_1 + 0x11) + lVar5;
    puStack_20 = &UNK_18044cb99;
    func_0x00018044c9f9();
    *(undefined ***)(uVar12 + 0x15) = &puStack_20;
    puStack_20 = (undefined *)(unaff_R14 ^ uVar3);
  }
  else {
    do {
      *(ulonglong *)(uVar12 + 0x390) = uVar12 + 0x500;
      if (*(short *)(uVar12 + 0x4d2) < 0x4495) {
        *(int *)(uVar12 + 0x4f0) = *(int *)(uVar12 + 0x4bc) + 0x17;
        *(undefined4 *)(*(longlong *)(*(longlong *)(uVar12 + 0x390) + 0x160) + -0x5f58) = 0;
        goto code_r0x00018044cbc7;
      }
      *(int *)(uVar12 + 0x4f0) = *(int *)(uVar12 + 0x4bc) + -0x3c;
      *(ulonglong *)(uVar12 + 0x3b0) = uVar12 + 0x688;
      *(longlong *)(uVar12 + 0x3a8) = *(longlong *)(uVar12 + 0x7c0) + -0x46ed;
      if (*(short *)(uVar12 + 0x4e6) < 0x7931) {
        *(undefined8 *)(uVar12 + 0x388) = *(undefined8 *)(uVar12 + 0x3b0);
        if (*(short *)(uVar12 + 0x4e6) < 0x5287) {
          lVar5 = **(longlong **)(uVar12 + 0x388);
          lVar6 = **(longlong **)(uVar12 + 0x3a8);
          *(undefined1 *)(uVar12 + 0x740) = 0;
          *(bool *)(uVar12 + 0x740) = lVar6 == lVar5 + -0x27b;
          goto code_r0x00018044cbc7;
        }
        *(int *)(uVar12 + 0x4f0) = -(-9 - *(int *)(uVar12 + 0x4bc));
        *(short *)(uVar12 + 0x4d2) = *(short *)(uVar12 + 0x4d2) + 0x74d0;
        *(ulonglong *)(uVar12 + 0x1f0) = uVar12 + 0x580;
        if (*(short *)(uVar12 + 0x4d2) < 0x6477) {
          *(longlong *)(*(longlong *)(uVar12 + 0x778) + -0x3f5) =
               **(longlong **)(uVar12 + 0x1f0) + -0x211;
          goto code_r0x00018044cbc7;
        }
        if (*(short *)(uVar12 + 0x4d6) < 0x7128) {
          *(short *)(uVar12 + 0x4d6) = *(short *)(uVar12 + 0x4d6) + 0x6a97;
          *(int *)(uVar12 + 0x2a8) = *(int *)(uVar12 + 0x4bc) + -0x2c;
          *(ulonglong *)(uVar12 + 0x2a0) = uVar12 + 0x500;
          if (*(short *)(uVar12 + 0x4d6) < 0x7d4e) {
            *(undefined4 *)(uVar12 + 0x4f0) = *(undefined4 *)(uVar12 + 0x2a8);
            *(undefined4 *)(*(longlong *)(*(longlong *)(uVar12 + 0x2a0) + 0x110) + -0x2631) = 0xe;
            goto code_r0x00018044cbc7;
          }
          *(ulonglong *)(uVar12 + 0x450) = uVar12 + 0x688;
          if (*(short *)(uVar12 + 0x4d2) < 0x7e52) {
            *(short *)(uVar12 + 0x4d2) = *(short *)(uVar12 + 0x4d2) + 0x19a2;
            *(undefined8 *)(uVar12 + 0x448) = **(undefined8 **)(uVar12 + 0x450);
            if (*(short *)(uVar12 + 0x4d2) < 0x7de4) {
              *(longlong *)(*(longlong *)(uVar12 + 0x7c0) + -0x46ed) =
                   *(longlong *)(uVar12 + 0x448) + -0x27b;
              *(int *)(uVar12 + 0x4f0) = *(int *)(uVar12 + 0x4bc) + -0x15;
              goto code_r0x00018044cbc7;
            }
            *(ulonglong *)(uVar12 + 0x408) = uVar12 + 0x788;
            if (*(short *)(uVar12 + 0x4de) < 0x7fdd) {
              iVar2 = **(int **)(uVar12 + 0x408);
              *(int *)(uVar12 + 0x4f0) = *(int *)(uVar12 + 0x4bc) + 4;
              *(int *)(*(longlong *)(uVar12 + 0x698) + -0x7446) = iVar2 + -0x7f8f;
              goto code_r0x00018044cbc7;
            }
          }
        }
code_r0x00018044dd76:
        *(undefined2 *)(uVar12 + 0x4e2) = 0x7029;
        *(undefined4 *)(uVar12 + 0x4f0) = 0x26;
        goto code_r0x00018044cbc7;
      }
      *(short *)(uVar12 + 0x4d2) = *(short *)(uVar12 + 0x4d2) + 0x1aee;
      if (0x635b < *(short *)(uVar12 + 0x4d2)) {
code_r0x00018044e965:
        *(short *)(uVar12 + 0x4ca) = *(short *)(uVar12 + 0x4ca) + 0x4082;
        *(ulonglong *)(uVar12 + 0x360) = uVar12 + 0x5e8;
        if (*(short *)(uVar12 + 0x4ca) < 0x61cd) {
          lVar5 = **(longlong **)(uVar12 + 0x360);
          *(int *)(uVar12 + 0x4f0) = *(int *)(uVar12 + 0x4bc) + -5;
          *(longlong *)(uVar12 + 0x358) = *(longlong *)(uVar12 + 0x5f0) + -0x4cbb;
          uVar8 = *(undefined8 *)(uVar12 + 0x358);
          *(undefined **)(puVar10 + -0x28) = &UNK_18044d852;
          uVar8 = func_0x0001807466a6(lVar5 + -0x386,uVar8);
          *(undefined8 *)(uVar12 + 0x350) = uVar8;
        }
        else {
          *(undefined2 *)(uVar12 + 0x4ee) = 0x63c6;
          *(undefined4 *)(uVar12 + 0x4f0) = 0x16;
        }
        goto code_r0x00018044cbc7;
      }
      *(undefined2 *)(uVar12 + 0x306) = 0x5c24;
      *(ulonglong *)(uVar12 + 0x2f8) = uVar12 + 0x500;
      *(undefined4 *)(uVar12 + 0x2f4) = 0;
      *(undefined **)(puVar10 + -8) = &UNK_18044dad4;
      lVar5 = FUN_180746640();
      lVar5 = -lVar5;
      puVar11 = puVar10 + lVar5;
      *(longlong *)(uVar12 + 0x2e8) = (longlong)puVar10 + lVar5;
      *(longlong *)(uVar12 + 0x2e0) = *(longlong *)(uVar12 + 0x2f8) + 0x48;
      *(int *)(uVar12 + 0x2dc) =
           *(int *)(uVar12 + 0x2f4) -
           ((*(int *)(uVar12 + 0x2f4) - *(int *)(uVar12 + 0x4bc)) + *(int *)(uVar12 + 0x2f4) + -0x37
           );
      if (*(short *)(uVar12 + 0x4d2) < *(short *)(uVar12 + 0x306)) {
        *(undefined4 *)(uVar12 + 0x4f0) = *(undefined4 *)(uVar12 + 0x2dc);
        **(longlong **)(uVar12 + 0x2e0) = -(-0x1060 - *(longlong *)(uVar12 + 0x2e8));
        goto code_r0x00018044cbc7;
      }
      sVar1 = *(short *)(uVar12 + 0x4ec);
      *(ulonglong *)(uVar12 - 0x70) = uVar12 + 0x500;
      if (0x8ab < sVar1) {
        iVar2 = **(int **)(*(longlong *)(*(longlong *)(uVar12 - 0x70) + 0x260) + -0x5e3c);
        *(int *)(uVar12 + 0x4f0) = *(int *)(uVar12 + 0x4bc) + 0x14;
        *(int *)(uVar12 + 0x78c) = iVar2 + 0x67f7;
        goto code_r0x00018044cbc7;
      }
      *(short *)(uVar12 + 0x4e0) = *(short *)(uVar12 + 0x4e0) + 0x2f27;
      *(undefined8 *)(uVar12 + 0x130) = *(undefined8 *)(uVar12 + 0x610);
      if (0x7f0e < *(short *)(uVar12 + 0x4e0)) goto code_r0x00018044dd76;
      *(int *)(uVar12 + 0x4f0) = *(int *)(uVar12 + 0x4bc) + -0x2c;
      *(ulonglong *)(uVar12 + 0x120) = uVar12 + 0x660;
      *(int *)(uVar12 + 0x114) = *(int *)(uVar12 + 0x638) + -0x3445;
      *(longlong *)(uVar12 + 0x108) = *(longlong *)(uVar12 + 0x678) + -0x78a3;
      *(int *)(uVar12 + 0x104) = *(int *)(uVar12 + 0x6a8) + -0x330c;
      *(longlong *)(uVar12 + 0xf8) = *(longlong *)(uVar12 + 0x568) + -0x4886;
      *(longlong *)(uVar12 + 0x118) = *(longlong *)(uVar12 + 0x130) + -0x2631;
      if (*(short *)(uVar12 + 0x4e0) < 0x7da) {
        iVar2 = **(int **)(uVar12 + 0x118);
        *(longlong *)(uVar12 + 0x8c0) = **(longlong **)(uVar12 + 0x120) + -0x621;
        *(int *)(uVar12 + 0x8c8) = *(int *)(uVar12 + 0x114) + 0x32c0;
        *(longlong *)(uVar12 + 0x8b8) = *(longlong *)(uVar12 + 0x108) + 0x76da;
        *(int *)(uVar12 + 0x870) = *(int *)(uVar12 + 0x104) + 0x3695;
        *(longlong *)(uVar12 + 0x878) = *(longlong *)(uVar12 + 0xf8) + 0x4438;
        *(int *)(uVar12 + 0x8a8) = -(-0x21ff - iVar2);
        *(undefined2 *)(uVar12 + 0x82e) = 0x16bf;
        *(undefined4 *)(uVar12 + 0x830) = 2;
        *(longlong *)(uVar12 + 0xf0) = (longlong)puVar10 + lVar5;
        do {
          uVar13 = (ulonglong)*(uint *)(uVar12 + 0x830);
          *(ulonglong *)(uVar12 + 0xe8) = uVar13;
          *(uint *)(uVar12 + 0xe4) = *(uint *)(uVar12 + 0x830);
          *(ulonglong *)(uVar12 + 0xd8) = uVar13 - 0xf;
        } while (0xe < uVar13 && uVar13 - 0xf != 0);
                    /* WARNING: Could not recover jumptable at 0x00018044f038. Too many branches */
                    /* WARNING: Treating indirect jump as call */
        (*(code *)(&UNK_180450990 + *(int *)(&UNK_180450990 + *(longlong *)(uVar12 + 0xe8) * 4)))
                  (*(longlong *)(uVar12 + 0xe8),
                   &UNK_180450990 + *(int *)(&UNK_180450990 + *(longlong *)(uVar12 + 0xe8) * 4));
        return;
      }
      while( true ) {
        *(int *)(uVar12 + 0x4f0) = *(int *)(uVar12 + 0x4bc) + -2;
        *(undefined2 *)(uVar12 - 0x42) = 0x6c2;
        *(undefined **)(puVar11 + -8) = &UNK_18044fefa;
        lVar5 = FUN_180746640(0x10,0x10);
        lVar5 = -lVar5;
        puVar10 = puVar11 + lVar5;
        sVar1 = *(short *)(uVar12 - 0x42);
        *(longlong *)(uVar12 + 0x430) = (longlong)puVar11 + lVar5;
        if (sVar1 <= *(short *)(uVar12 + 0x4d2)) {
          *(longlong *)(uVar12 + 0x660) = *(longlong *)(uVar12 + 0x430) + 0x5f58;
          *(undefined8 *)(uVar12 + 0x428) = 0;
          *(undefined8 *)(uVar12 + 0x420) = 0x10;
          *(undefined **)(puVar11 + lVar5 + -8) = &UNK_18044d11a;
          lVar6 = FUN_180746640();
          lVar6 = -lVar6;
          *(undefined1 **)(uVar12 + 0x5f8) = puVar11 + lVar6 + lVar5 + 0x773b;
          *(undefined **)(puVar11 + lVar6 + lVar5 + -8) = &UNK_18044d139;
          lVar7 = FUN_180746640();
          *(undefined1 **)(uVar12 + 0x7b8) =
               puVar11 + (((lVar6 + lVar5) - lVar7) - (*(longlong *)(uVar12 + 0x428) + -0x4cf1));
          goto code_r0x00018044cbc7;
        }
        *(ulonglong *)(uVar12 + 0x3d0) = uVar12 + 0x500;
        if (*(short *)(uVar12 + 0x4e4) < 0x6263) {
          lVar5 = *(longlong *)(*(longlong *)(uVar12 + 0x3d0) + 0x260);
          *(int *)(uVar12 + 0x4f0) = *(int *)(uVar12 + 0x4bc) + -3;
          **(int **)(lVar5 + -0x5e3c) = *(int *)(uVar12 + 0x550) + -0x5e4a;
          goto code_r0x00018044cbc7;
        }
        if (0x1844 < *(short *)(uVar12 + 0x4ca)) {
          *(int *)(uVar12 + 0x4f0) = *(int *)(uVar12 + 0x4bc) + -1;
          *(longlong *)(uVar12 + 0x5f0) = -(-0x4cbb - (*(longlong *)(uVar12 + 0x7a8) + -0x5e9a));
          *(longlong *)(uVar12 + 0x5e8) = *(longlong *)(uVar12 + 0x548) + -0xcc6;
          goto code_r0x00018044cbc7;
        }
        *(short *)(uVar12 + 0x4ee) = *(short *)(uVar12 + 0x4ee) + 0x56ff;
        *(ulonglong *)(uVar12 + 0x368) = uVar12 + 0x500;
        if (0x7059 < *(short *)(uVar12 + 0x4ee)) {
          *(short *)(uVar12 + 0x4d8) = *(short *)(uVar12 + 0x4d8) + 0x19c0;
          sVar1 = *(short *)(uVar12 + 0x4d8);
          *(undefined8 *)(uVar12 - 0x30) = *(undefined8 *)(uVar12 + 0x698);
          if (sVar1 < 0x1d98) {
            lVar6 = *(longlong *)(uVar12 - 0x30);
            *(int *)(uVar12 + 0x4f0) = *(int *)(uVar12 + 0x4bc) + -0x12;
            *(longlong *)(uVar12 + 0x228) = lVar6 + -0x7446;
            if (*(short *)(uVar12 + 0x4d8) < 0x30ee) {
              **(undefined4 **)(uVar12 + 0x228) = 4;
              goto code_r0x00018044cbc7;
            }
            *(int *)(uVar12 + 0x17c) = -(-9 - *(int *)(uVar12 + 0x4bc));
            *(ulonglong *)(uVar12 + 0x170) = uVar12 + 0x610;
            if (0x4e28 < *(short *)(uVar12 + 0x4e8)) {
              *(short *)(uVar12 + 0x4e4) = *(short *)(uVar12 + 0x4e4) + 0x6460;
              *(undefined8 *)(uVar12 + 0x230) = *(undefined8 *)(uVar12 + 0x758);
              if (*(short *)(uVar12 + 0x4e4) < 0x7ef) goto code_r0x0001804506bf;
              *(int *)(uVar12 + 0x4f0) = *(int *)(uVar12 + 0x4bc) + -1;
              *(longlong *)(uVar12 + 0x600) =
                   *(longlong *)(*(longlong *)(uVar12 + 0x230) + -0x7ebf) + 0x3652;
              goto code_r0x00018044cbc7;
            }
            *(undefined4 *)(uVar12 + 0x4f0) = *(undefined4 *)(uVar12 + 0x17c);
            *(undefined8 *)(uVar12 + 0x168) = **(undefined8 **)(uVar12 + 0x170);
            if (*(short *)(uVar12 + 0x4e8) < 0x3e56) {
              *(undefined4 *)(*(longlong *)(uVar12 + 0x168) + -0x2631) = _UNK_1807c4eb0;
              goto code_r0x00018044cbc7;
            }
          }
          else {
            *(short *)(uVar12 + 0x4ca) = *(short *)(uVar12 + 0x4ca) + 0x71ce;
            *(ulonglong *)(uVar12 + 0x4a8) = uVar12 + 0x558;
            if (*(short *)(uVar12 + 0x4ca) < 100) {
              lVar6 = **(longlong **)(uVar12 + 0x4a8);
              *(int *)(uVar12 + 0x4f0) = *(int *)(uVar12 + 0x4bc) + -0x20;
              *(short *)(uVar12 + 0x4ca) = *(short *)(uVar12 + 0x4ca) + 0x5e4b;
              *(undefined8 *)(uVar12 + 0x440) = *(undefined8 *)(uVar12 + 0x548);
              *(longlong *)(uVar12 + 0x438) = lVar6 + -0x595;
              puVar10 = puVar11 + lVar5;
              if (0x2e2a < *(short *)(uVar12 + 0x4ca)) goto code_r0x00018044e965;
              *(undefined2 *)(*(longlong *)(uVar12 + 0x440) + -0x100c) =
                   **(undefined2 **)(uVar12 + 0x438);
              goto code_r0x00018044cbc7;
            }
          }
          *(undefined4 *)(uVar12 + 0x4f0) = 0x4c;
          *(undefined2 *)(uVar12 + 0x4e0) = 0x5d0b;
          goto code_r0x00018044cbc7;
        }
        *(undefined4 *)(uVar12 + 0x164) = *(undefined4 *)(*(longlong *)(uVar12 + 0x368) + 0x298);
        if (0x72c5 < *(short *)(uVar12 + 0x4ee)) goto code_r0x00018044dd76;
        *(short *)(uVar12 + 0x4ee) = -(-0x43f9 - *(short *)(uVar12 + 0x4ee));
        *(bool *)(uVar12 + 0x163) = *(int *)(uVar12 + 0x164) == 0x5408;
        if (*(short *)(uVar12 + 0x4ee) < 0x609a) {
          if ((*(byte *)(uVar12 + 0x163) & 1) == 0) {
            *(undefined2 *)(uVar12 + 0x4cc) = 0x6307;
            *(undefined4 *)(uVar12 + 0x4f0) = 5;
          }
          else {
            *(undefined4 *)(uVar12 + 0x4f0) = 0x43;
            *(undefined2 *)(uVar12 + 0x4d6) = 0x4dd8;
          }
          goto code_r0x00018044cbc7;
        }
        if (*(short *)(uVar12 + 0x4fc) < 0x56a5) break;
        *(ulonglong *)(uVar12 + 0x370) = uVar12 + 0x500;
        if (0x3cef < *(short *)(uVar12 + 0x4fc)) {
          if ((*(byte *)(*(longlong *)(uVar12 + 0x370) + 0x248) & 1) == 0) {
            *(undefined2 *)(uVar12 + 0x4dc) = 0x18cb;
            *(undefined4 *)(uVar12 + 0x4f0) = 0x3d;
          }
          else {
            *(undefined4 *)(uVar12 + 0x4f0) = 0x52;
            *(undefined2 *)(uVar12 + 0x4ce) = 32000;
          }
          goto code_r0x00018044cbc7;
        }
code_r0x0001804506bf:
        if (0x1f98 < *(short *)(uVar12 + 0x4e2)) {
          puVar9 = (undefined8 *)(*(longlong *)(uVar12 + 0x620) + -0x39da);
          *(int *)(uVar12 + 0x4f0) = *(int *)(uVar12 + 0x4bc) + -0x17;
          uVar8 = *puVar9;
          *(longlong *)(uVar12 + 0x310) = *(longlong *)(uVar12 + 0x5b0) + -0x4472;
          *(undefined8 **)(uVar12 + 0x308) = puVar9;
          *(undefined **)(puVar11 + lVar5 + -0x28) = &UNK_18044da70;
          func_0x00018074608e(uVar8);
          **(undefined8 **)(uVar12 + 0x308) = *(undefined8 *)(uVar12 + 0x310);
          goto code_r0x00018044cbc7;
        }
        *(ulonglong *)(uVar12 + 0x128) = uVar12 + 0x500;
        if (0x2a6d < *(short *)(uVar12 + 0x4fe)) {
          piVar4 = *(int **)(*(longlong *)(*(longlong *)(uVar12 + 0x128) + 0x2c0) + -0x46ed);
          *(int *)(uVar12 + 0x4f0) = *(int *)(uVar12 + 0x4bc) + -5;
          *(int *)(uVar12 + 0x560) = *piVar4 + 0x529a;
          goto code_r0x00018044cbc7;
        }
        *(short *)(uVar12 + 0x4ca) = *(short *)(uVar12 + 0x4ca) + 0x701d;
        puVar11 = puVar11 + lVar5;
        if (0xff3 < *(short *)(uVar12 + 0x4ca)) {
          *(int *)(uVar12 + 0x4f0) = -(-0x19 - *(int *)(uVar12 + 0x4bc));
          *(longlong *)(uVar12 + 0x558) = -(-0x595 - (*(longlong *)(uVar12 + 0x6b0) + -0x89f));
          goto code_r0x00018044cbc7;
        }
      }
      *(int *)(uVar12 + 0x41c) = *(int *)(uVar12 + 0x4bc) + 0xc;
      *(undefined8 *)(uVar12 + 0x410) = *(undefined8 *)(uVar12 + 0x778);
    } while (0x591b < *(short *)(uVar12 + 0x4ee));
    *(undefined4 *)(uVar12 + 0x4f0) = *(undefined4 *)(uVar12 + 0x41c);
    *(longlong *)(uVar12 + 0x530) = *(longlong *)(*(longlong *)(uVar12 + 0x410) + -0x3f5) + 0x5b2e;
  }
code_r0x00018044cbc7:
  do {
    uVar13 = (ulonglong)*(uint *)(uVar12 + 0x4f0);
    *(ulonglong *)(uVar12 + 0x4c0) = uVar13;
    *(uint *)(uVar12 + 0x4bc) = *(uint *)(uVar12 + 0x4f0);
    *(ulonglong *)(uVar12 + 0x4b0) = uVar13 - 0x54;
  } while (0x53 < uVar13 && uVar13 - 0x54 != 0);
                    /* WARNING: Could not recover jumptable at 0x00018044cc07. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (*(code *)(&UNK_18045083c + *(int *)(&UNK_18045083c + *(longlong *)(uVar12 + 0x4c0) * 4)))
            (*(longlong *)(uVar12 + 0x4c0),
             &UNK_18045083c + *(int *)(&UNK_18045083c + *(longlong *)(uVar12 + 0x4c0) * 4));
  return;
}

