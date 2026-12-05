
/* WARNING: Possible PIC construction at 0x00018002c714: Changing call to branch */
/* WARNING: Removing unreachable block (ram,0x00018002c719) */

void FUN_18002c6c0(undefined8 param_1,undefined8 param_2,longlong param_3,ushort param_4)

{
  uint uVar1;
  longlong lVar2;
  undefined1 auVar3 [16];
  undefined1 auVar4 [16];
  short sVar5;
  int iVar6;
  ulonglong uVar7;
  longlong *unaff_RBP;
  ulonglong unaff_RSI;
  ulonglong uVar8;
  bool bVar9;
  byte in_AF;
  char cVar10;
  
  cVar10 = (in_AF & 1) != 0;
  func_0x0001800500fd();
  func_0x00018002c616();
  param_4 = param_4 | 0x3e7a;
  uVar7 = func_0x00018002c7d3();
  uVar8 = -(param_3 + 0x18);
  auVar3._8_8_ = 0;
  auVar3._0_8_ = uVar7;
  auVar4._8_8_ = 0;
  auVar4._0_8_ = unaff_RSI;
  auVar3 = auVar3 * auVar4;
  iVar6 = auVar3._0_4_;
  bVar9 = auVar3._8_8_ != 0;
  if (uVar8 != 0) {
    sVar5 = CONCAT11(((longlong)uVar8 < 0) << 7 | (uVar8 == 0) << 6 | cVar10 << 4 |
                     ((POPCOUNT(uVar8 & 0xff) & 1U) == 0) << 2 | 2U | bVar9,auVar3[0]);
    iVar6 = (int)CONCAT62(auVar3._2_6_,sVar5);
    if (bVar9 == (longlong)uVar8 < 0) {
      uVar1 = *(uint *)((longlong)unaff_RBP + 0x1e);
      *(ushort *)((longlong)unaff_RBP + 0x1e) = (param_4 | 0x35a) - ((short)param_3 + -0x52e6);
      unaff_RBP[-1] = (ulonglong)uVar1 + 0x20;
      if (*(short *)((longlong)unaff_RBP + 0x1e) < sVar5) {
        iVar6 = *(int *)(*(longlong *)unaff_RBP[-1] + -0x118a);
        *(int *)(unaff_RBP + 4) = *(int *)((longlong)unaff_RBP + 0xc) + -4;
        *(int *)((longlong)unaff_RBP + 0x44) = iVar6 + 0x1fb8;
      }
      else {
        *(short *)((longlong)unaff_RBP + 0x1e) = -(-0x3db8 - *(short *)((longlong)unaff_RBP + 0x1e))
        ;
        *(int *)(unaff_RBP + 4) = *(int *)((longlong)unaff_RBP + 0xc) + -8;
        *(int *)((longlong)unaff_RBP + -0x24) = (int)unaff_RBP[8] + -0xc9e;
        if (*(short *)((longlong)unaff_RBP + 0x1e) < 0x4f4f) {
          *(short *)((longlong)unaff_RBP + 0x1e) = *(short *)((longlong)unaff_RBP + 0x1e) + 0x5b02;
          unaff_RBP[-9] = (longlong)(unaff_RBP + 10);
          if (0x7104 < *(short *)((longlong)unaff_RBP + 0x1e)) goto code_r0x00018002c7e3;
          lVar2 = *(longlong *)unaff_RBP[-9];
          *(short *)((longlong)unaff_RBP + 0x1e) =
               -(-0x5c85 - *(short *)((longlong)unaff_RBP + 0x1e));
          unaff_RBP[-4] = lVar2 + -0x118a;
          if (0xe3 < *(short *)((longlong)unaff_RBP + 0x1e)) {
            *(undefined4 *)unaff_RBP[-4] = *(undefined4 *)((longlong)unaff_RBP + -0x24);
            goto code_r0x00018002c71b;
          }
        }
        do {
          unaff_RBP[-7] = (longlong)(unaff_RBP + 0x10);
          if (0x6295 < *(short *)((longlong)unaff_RBP + 0x1e)) {
            lVar2 = *(longlong *)unaff_RBP[-7];
            *(int *)(unaff_RBP + 4) = *(int *)((longlong)unaff_RBP + 0xc) + 2;
            *(longlong *)(unaff_RBP[0xb] + -0x1cc5) = lVar2 + -0x3bc4;
            goto code_r0x00018002c71b;
          }
code_r0x00018002c7e3:
        } while (0x1584 < *(short *)((longlong)unaff_RBP + 0x1e));
        lVar2 = *(longlong *)(unaff_RBP[0xb] + -0x1cc5);
        *(int *)(unaff_RBP + 4) = *(int *)((longlong)unaff_RBP + 0xc) + 3;
        unaff_RBP[0xe] = lVar2 + 0x3cdf;
      }
code_r0x00018002c71b:
      do {
        uVar7 = (ulonglong)*(uint *)(unaff_RBP + 4);
        unaff_RBP[2] = uVar7;
        *(uint *)((longlong)unaff_RBP + 0xc) = *(uint *)(unaff_RBP + 4);
        *unaff_RBP = uVar7 - 9;
      } while (8 < uVar7 && uVar7 - 9 != 0);
                    /* WARNING: Could not recover jumptable at 0x00018002c74c. Too many branches */
                    /* WARNING: Treating indirect jump as call */
      (*(code *)(&UNK_18002ccd4 + *(int *)(&UNK_18002ccd4 + unaff_RBP[2] * 4)))
                (unaff_RBP[2],&UNK_18002ccd4 + *(int *)(&UNK_18002ccd4 + unaff_RBP[2] * 4));
      return;
    }
  }
  FUN_18000c670(unaff_RBP[-2],unaff_RBP[-3],iVar6 + -0x30828070);
  return;
}

