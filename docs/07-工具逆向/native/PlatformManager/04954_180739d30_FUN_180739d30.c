
int FUN_180739d30(longlong *param_1,int param_2)

{
  byte bVar1;
  longlong lVar2;
  int iVar3;
  char cVar4;
  int iVar5;
  int iVar6;
  undefined4 uVar7;
  undefined *puVar8;
  byte bVar9;
  ushort uVar10;
  uint uVar11;
  uint uVar12;
  longlong *plVar13;
  ulonglong uVar14;
  uint uVar15;
  longlong lVar16;
  uint uVar17;
  uint uVar18;
  ulonglong uVar19;
  undefined2 uVar20;
  undefined1 *puVar21;
  undefined1 *puVar22;
  uint uVar23;
  byte *pbVar24;
  uint uVar25;
  int iStackX_18;
  uint uStackX_20;
  undefined2 uStack_68;
  undefined1 uStack_66;
  undefined1 uStack_65;
  uint uStack_64;
  uint uStack_60;
  uint uStack_5c;
  undefined1 *puStack_58;
  
  plVar13 = param_1;
  iVar5 = func_0x00018073b790();
  if (((iVar5 != 0) || (plVar13[2] == 0)) || ((*plVar13 == 0 && ((int)plVar13[1] != 0)))) {
    return -2;
  }
  lVar2 = plVar13[5];
  if (*(int *)(lVar2 + 8) == 0x3f3f) {
    *(undefined4 *)(lVar2 + 8) = 0x3f40;
  }
  uStackX_20 = *(uint *)(plVar13 + 3);
  uVar19 = (ulonglong)uStackX_20;
  iVar5 = *(int *)(lVar2 + 8);
  puVar21 = (undefined1 *)plVar13[2];
  uVar18 = *(uint *)(plVar13 + 1);
  pbVar24 = (byte *)*plVar13;
  uVar25 = *(uint *)(lVar2 + 0x48);
  uVar17 = *(uint *)(lVar2 + 0x4c);
  iStackX_18 = 0;
  uStack_64 = uStackX_20;
  puStack_58 = puVar21;
  uStack_5c = uVar18;
  do {
    if (0x1e < iVar5 - 0x3f34U) {
      return -2;
    }
    uVar14 = 0;
    uVar11 = 0;
    uVar23 = (uint)uVar19;
    uVar12 = uVar18;
    switch(iVar5 - 0x3f34U) {
    case 0:
      if (*(uint *)(lVar2 + 0x10) == 0) {
        *(undefined4 *)(lVar2 + 8) = 0x3f40;
        break;
      }
      for (; uVar17 < 0x10; uVar17 = uVar17 + 8) {
        uVar12 = 0;
        if (uVar18 == 0) goto code_r0x00018073b30b;
        bVar9 = *pbVar24;
        uVar18 = uVar18 - 1;
        pbVar24 = pbVar24 + 1;
        uVar25 = uVar25 + ((uint)bVar9 << ((byte)uVar17 & 0x1f));
      }
      if (((*(uint *)(lVar2 + 0x10) & 2) == 0) || (uVar25 != 0x8b1f)) {
        *(undefined4 *)(lVar2 + 0x18) = 0;
        if (*(longlong *)(lVar2 + 0x28) != 0) {
          *(undefined4 *)(*(longlong *)(lVar2 + 0x28) + 0x40) = 0xffffffff;
        }
        if (((*(byte *)(lVar2 + 0x10) & 1) == 0) ||
           (uVar12 = (uVar25 & 0xff) * 0x100 + (uVar25 >> 8), uVar12 != (uVar12 / 0x1f) * 0x1f)) {
          param_1[4] = (longlong)&UNK_1807755a8;
          *(undefined4 *)(lVar2 + 8) = 0x3f51;
        }
        else {
          if (((byte)uVar25 & 0xf) != 8) goto code_r0x000180739ef8;
          uVar17 = uVar17 - 4;
          uVar12 = (uVar25 >> 4 & 0xf) + 8;
          if (*(int *)(lVar2 + 0x30) == 0) {
            *(uint *)(lVar2 + 0x30) = uVar12;
          }
          if ((uVar12 < 0x10) && (uVar12 <= *(uint *)(lVar2 + 0x30))) {
            *(int *)(lVar2 + 0x1c) = 1 << (sbyte)uVar12;
            uVar7 = func_0x00018073e130(0,0,0);
            *(undefined4 *)(lVar2 + 0x20) = uVar7;
            *(undefined4 *)((longlong)param_1 + 0x4c) = uVar7;
            uVar17 = 0;
            *(uint *)(lVar2 + 8) = ~(uVar25 >> 0xc) & 2 | 0x3f3d;
            uVar25 = 0;
            goto code_r0x00018073a478;
          }
          param_1[4] = (longlong)&UNK_1807755e0;
          *(undefined4 *)(lVar2 + 8) = 0x3f51;
          uVar25 = uVar25 >> 4;
        }
        break;
      }
      if (*(int *)(lVar2 + 0x30) == 0) {
        *(undefined4 *)(lVar2 + 0x30) = 0xf;
      }
      uVar7 = func_0x0001807399c0(0,0,0);
      *(undefined4 *)(lVar2 + 0x20) = uVar7;
      uStack_68 = 0x8b1f;
      uVar7 = func_0x0001807399c0(*(undefined4 *)(lVar2 + 0x20),&uStack_68,2);
      uVar25 = 0;
      uVar17 = 0;
      *(undefined4 *)(lVar2 + 0x20) = uVar7;
      *(undefined4 *)(lVar2 + 8) = 0x3f35;
      goto code_r0x00018073a478;
    case 1:
      for (; uVar17 < 0x10; uVar17 = uVar17 + 8) {
        if (uVar18 == 0) {
          uVar12 = 0;
          goto code_r0x00018073b30b;
        }
        bVar9 = *pbVar24;
        uVar18 = uVar18 - 1;
        pbVar24 = pbVar24 + 1;
        uVar25 = uVar25 + ((uint)bVar9 << ((byte)uVar17 & 0x1f));
      }
      *(uint *)(lVar2 + 0x18) = uVar25;
      if ((char)uVar25 == '\b') {
        if ((uVar25 & 0xe000) == 0) {
          if (*(uint **)(lVar2 + 0x28) != (uint *)0x0) {
            **(uint **)(lVar2 + 0x28) = uVar25 >> 8 & 1;
          }
          if (((*(uint *)(lVar2 + 0x18) & 0x200) != 0) && ((*(byte *)(lVar2 + 0x10) & 4) != 0)) {
            uStack_68 = (undefined2)uVar25;
            uVar7 = func_0x0001807399c0(*(undefined4 *)(lVar2 + 0x20),&uStack_68,2);
            *(undefined4 *)(lVar2 + 0x20) = uVar7;
          }
          *(undefined4 *)(lVar2 + 8) = 0x3f36;
          uVar25 = uVar11;
          uVar17 = uVar11;
          do {
            uVar12 = 0;
            if (uVar18 == 0) goto code_r0x00018073b30b;
            bVar9 = *pbVar24;
            uVar12 = uVar17 + 8;
            uVar18 = uVar18 - 1;
            pbVar24 = pbVar24 + 1;
            uVar25 = uVar25 + ((uint)bVar9 << ((byte)uVar17 & 0x1f));
joined_r0x00018073a05a:
            uVar17 = uVar12;
          } while (uVar12 < 0x20);
          if (*(longlong *)(lVar2 + 0x28) != 0) {
            *(uint *)(*(longlong *)(lVar2 + 0x28) + 4) = uVar25;
          }
          if (((*(uint *)(lVar2 + 0x18) & 0x200) != 0) && ((*(byte *)(lVar2 + 0x10) & 4) != 0)) {
            uStack_68 = (undefined2)uVar25;
            uStack_65 = (undefined1)(uVar25 >> 0x18);
            uStack_66 = (undefined1)(uVar25 >> 0x10);
            uVar7 = func_0x0001807399c0(*(undefined4 *)(lVar2 + 0x20),&uStack_68,4);
            *(undefined4 *)(lVar2 + 0x20) = uVar7;
          }
          *(undefined4 *)(lVar2 + 8) = 0x3f37;
          uVar25 = uVar11;
          uVar17 = uVar11;
          do {
            uVar12 = 0;
            if (uVar18 == 0) goto code_r0x00018073b30b;
            bVar9 = *pbVar24;
            uVar12 = uVar17 + 8;
            uVar18 = uVar18 - 1;
            pbVar24 = pbVar24 + 1;
            uVar25 = uVar25 + ((uint)bVar9 << ((byte)uVar17 & 0x1f));
joined_r0x00018073a0e6:
            uVar17 = uVar12;
          } while (uVar12 < 0x10);
          if (*(longlong *)(lVar2 + 0x28) != 0) {
            *(uint *)(*(longlong *)(lVar2 + 0x28) + 8) = uVar25 & 0xff;
            *(uint *)(*(longlong *)(lVar2 + 0x28) + 0xc) = uVar25 >> 8;
          }
          if (((*(uint *)(lVar2 + 0x18) & 0x200) != 0) && ((*(byte *)(lVar2 + 0x10) & 4) != 0)) {
            uStack_68 = (undefined2)uVar25;
            uVar7 = func_0x0001807399c0(*(undefined4 *)(lVar2 + 0x20),&uStack_68,2);
            *(undefined4 *)(lVar2 + 0x20) = uVar7;
          }
          *(undefined4 *)(lVar2 + 8) = 0x3f38;
          uVar25 = uVar11;
          uVar17 = uVar11;
          goto code_r0x00018073a167;
        }
        param_1[4] = (longlong)&UNK_1807755f8;
        *(undefined4 *)(lVar2 + 8) = 0x3f51;
      }
      else {
code_r0x000180739ef8:
        param_1[4] = (longlong)&UNK_1807755c0;
        *(undefined4 *)(lVar2 + 8) = 0x3f51;
      }
      break;
    case 2:
      uVar12 = uVar17;
      goto joined_r0x00018073a05a;
    case 3:
      uVar12 = uVar17;
      goto joined_r0x00018073a0e6;
    case 4:
code_r0x00018073a167:
      if ((*(uint *)(lVar2 + 0x18) & 0x400) == 0) {
        uVar11 = uVar25;
        if (*(longlong *)(lVar2 + 0x28) != 0) {
          *(undefined8 *)(*(longlong *)(lVar2 + 0x28) + 0x10) = 0;
        }
      }
      else {
        for (; uVar17 < 0x10; uVar17 = uVar17 + 8) {
          uVar12 = 0;
          if (uVar18 == 0) goto code_r0x00018073b30b;
          bVar9 = *pbVar24;
          uVar18 = uVar18 - 1;
          pbVar24 = pbVar24 + 1;
          uVar25 = uVar25 + ((uint)bVar9 << ((byte)uVar17 & 0x1f));
        }
        *(uint *)(lVar2 + 0x50) = uVar25;
        if (*(longlong *)(lVar2 + 0x28) != 0) {
          *(uint *)(*(longlong *)(lVar2 + 0x28) + 0x18) = uVar25;
        }
        uVar17 = uVar11;
        if (((*(uint *)(lVar2 + 0x18) & 0x200) != 0) && ((*(byte *)(lVar2 + 0x10) & 4) != 0)) {
          uStack_68 = (undefined2)uVar25;
          uVar7 = func_0x0001807399c0(*(undefined4 *)(lVar2 + 0x20),&uStack_68,2);
          *(undefined4 *)(lVar2 + 0x20) = uVar7;
        }
      }
      uVar25 = uVar11;
      *(undefined4 *)(lVar2 + 8) = 0x3f39;
    case 5:
      if ((*(uint *)(lVar2 + 0x18) & 0x400) == 0) {
code_r0x00018073a286:
        *(undefined4 *)(lVar2 + 0x50) = 0;
        *(undefined4 *)(lVar2 + 8) = 0x3f3a;
code_r0x00018073a292:
        if ((*(uint *)(lVar2 + 0x18) & 0x800) == 0) {
          if (*(longlong *)(lVar2 + 0x28) != 0) {
            *(undefined8 *)(*(longlong *)(lVar2 + 0x28) + 0x20) = 0;
          }
code_r0x00018073a32b:
          *(undefined4 *)(lVar2 + 0x50) = 0;
          *(undefined4 *)(lVar2 + 8) = 0x3f3b;
code_r0x00018073a337:
          uVar19 = 0;
          if ((*(uint *)(lVar2 + 0x18) & 0x1000) == 0) {
            if (*(longlong *)(lVar2 + 0x28) != 0) {
              *(undefined8 *)(*(longlong *)(lVar2 + 0x28) + 0x30) = 0;
            }
code_r0x00018073a3cb:
            uVar19 = (ulonglong)uStackX_20;
            *(undefined4 *)(lVar2 + 8) = 0x3f3c;
            puVar21 = puStack_58;
code_r0x00018073a3df:
            if ((*(uint *)(lVar2 + 0x18) & 0x200) != 0) {
              for (; uVar17 < 0x10; uVar17 = uVar17 + 8) {
                uVar12 = 0;
                if (uVar18 == 0) goto code_r0x00018073b30b;
                bVar9 = *pbVar24;
                uVar18 = uVar18 - 1;
                pbVar24 = pbVar24 + 1;
                uVar25 = uVar25 + ((uint)bVar9 << ((byte)uVar17 & 0x1f));
              }
              if (((*(byte *)(lVar2 + 0x10) & 4) != 0) && (uVar25 != *(ushort *)(lVar2 + 0x20))) {
                param_1[4] = (longlong)&UNK_180775618;
                *(undefined4 *)(lVar2 + 8) = 0x3f51;
                break;
              }
              uVar25 = 0;
              uVar17 = uVar25;
            }
            if (*(longlong *)(lVar2 + 0x28) != 0) {
              *(uint *)(*(longlong *)(lVar2 + 0x28) + 0x3c) = *(int *)(lVar2 + 0x18) >> 9 & 1;
              *(undefined4 *)(*(longlong *)(lVar2 + 0x28) + 0x40) = 1;
            }
            uVar7 = func_0x0001807399c0(0,0,0);
            *(undefined4 *)(lVar2 + 0x20) = uVar7;
            *(undefined4 *)((longlong)param_1 + 0x4c) = uVar7;
code_r0x00018073a470:
            *(undefined4 *)(lVar2 + 8) = 0x3f3f;
code_r0x00018073a478:
            uVar19 = (ulonglong)uStackX_20;
            puVar21 = puStack_58;
            break;
          }
          uVar12 = uVar18;
          if (uVar18 != 0) {
            do {
              uVar12 = (int)uVar19 + 1;
              uVar14 = (ulonglong)uVar12;
              bVar9 = pbVar24[uVar19];
              lVar16 = *(longlong *)(lVar2 + 0x28);
              if (((lVar16 != 0) && (*(longlong *)(lVar16 + 0x30) != 0)) &&
                 (*(uint *)(lVar2 + 0x50) < *(uint *)(lVar16 + 0x38))) {
                *(byte *)((ulonglong)*(uint *)(lVar2 + 0x50) + *(longlong *)(lVar16 + 0x30)) = bVar9
                ;
                *(int *)(lVar2 + 0x50) = *(int *)(lVar2 + 0x50) + 1;
              }
            } while ((bVar9 != 0) && (uVar19 = uVar14, uVar12 < uVar18));
            if (((*(uint *)(lVar2 + 0x18) & 0x200) != 0) && ((*(byte *)(lVar2 + 0x10) & 4) != 0)) {
              uVar7 = func_0x0001807399c0(*(undefined4 *)(lVar2 + 0x20),pbVar24,uVar14);
              *(undefined4 *)(lVar2 + 0x20) = uVar7;
            }
            uVar18 = uVar18 - uVar12;
            pbVar24 = pbVar24 + uVar14;
            uVar12 = uVar18;
            if (bVar9 == 0) goto code_r0x00018073a3cb;
          }
        }
        else {
          uVar12 = uVar18;
          if (uVar18 != 0) {
            do {
              uVar12 = (int)uVar14 + 1;
              uVar19 = (ulonglong)uVar12;
              bVar9 = pbVar24[uVar14];
              lVar16 = *(longlong *)(lVar2 + 0x28);
              if (((lVar16 != 0) && (*(longlong *)(lVar16 + 0x20) != 0)) &&
                 (*(uint *)(lVar2 + 0x50) < *(uint *)(lVar16 + 0x28))) {
                *(byte *)((ulonglong)*(uint *)(lVar2 + 0x50) + *(longlong *)(lVar16 + 0x20)) = bVar9
                ;
                *(int *)(lVar2 + 0x50) = *(int *)(lVar2 + 0x50) + 1;
              }
            } while ((bVar9 != 0) && (uVar14 = uVar19, uVar12 < uVar18));
            if (((*(uint *)(lVar2 + 0x18) & 0x200) != 0) && ((*(byte *)(lVar2 + 0x10) & 4) != 0)) {
              uVar7 = func_0x0001807399c0(*(undefined4 *)(lVar2 + 0x20),pbVar24,uVar19);
              *(undefined4 *)(lVar2 + 0x20) = uVar7;
            }
            uVar12 = uVar18 - uVar12;
            pbVar24 = pbVar24 + uVar19;
            uVar18 = uVar12;
            if (bVar9 == 0) goto code_r0x00018073a32b;
          }
        }
      }
      else {
        uVar11 = *(uint *)(lVar2 + 0x50);
        uVar23 = uVar11;
        if (uVar18 < uVar11) {
          uVar23 = uVar18;
        }
        uVar12 = uVar18;
        if (uVar23 != 0) {
          lVar16 = *(longlong *)(lVar2 + 0x28);
          if ((lVar16 != 0) && (*(longlong *)(lVar16 + 0x10) != 0)) {
            uVar11 = *(int *)(lVar16 + 0x18) - uVar11;
            uVar12 = uVar23;
            if (*(uint *)(lVar16 + 0x1c) < uVar23 + uVar11) {
              uVar12 = *(uint *)(lVar16 + 0x1c) - uVar11;
            }
            func_0x000180746604((ulonglong)uVar11 + *(longlong *)(lVar16 + 0x10),pbVar24,uVar12);
          }
          if (((*(uint *)(lVar2 + 0x18) & 0x200) != 0) && ((*(byte *)(lVar2 + 0x10) & 4) != 0)) {
            uVar7 = func_0x0001807399c0(*(undefined4 *)(lVar2 + 0x20),pbVar24,uVar23);
            *(undefined4 *)(lVar2 + 0x20) = uVar7;
          }
          uVar12 = uVar18 - uVar23;
          pbVar24 = pbVar24 + uVar23;
          *(int *)(lVar2 + 0x50) = *(int *)(lVar2 + 0x50) - uVar23;
        }
        uVar18 = uVar12;
        if (*(int *)(lVar2 + 0x50) == 0) goto code_r0x00018073a286;
      }
code_r0x00018073b30b:
      uVar18 = uStack_64;
      param_1[2] = (longlong)puStack_58;
      *param_1 = (longlong)pbVar24;
      *(uint *)(param_1 + 3) = uStackX_20;
      *(uint *)(param_1 + 1) = uVar12;
      *(uint *)(lVar2 + 0x4c) = uVar17;
      *(uint *)(lVar2 + 0x48) = uVar25;
      if (((*(int *)(lVar2 + 0x34) == 0) &&
          (((uStack_64 == *(uint *)(param_1 + 3) || (0x3f50 < *(int *)(lVar2 + 8))) ||
           ((0x3f4d < *(int *)(lVar2 + 8) && (param_2 == 4)))))) ||
         (iVar5 = FUN_18073b7d0(param_1,param_1[2],uStack_64 - (int)param_1[3]), iVar5 == 0)) {
        uVar18 = uVar18 - (int)param_1[3];
        uStack_5c = uStack_5c - (int)param_1[1];
        *(int *)((longlong)param_1 + 0x1c) = *(int *)((longlong)param_1 + 0x1c) + uVar18;
        *(int *)((longlong)param_1 + 0xc) = *(int *)((longlong)param_1 + 0xc) + uStack_5c;
        *(int *)(lVar2 + 0x24) = *(int *)(lVar2 + 0x24) + uVar18;
        if (((*(byte *)(lVar2 + 0x10) & 4) != 0) && (uVar18 != 0)) {
          if (*(int *)(lVar2 + 0x18) == 0) {
            uVar7 = func_0x00018073e130(*(undefined4 *)(lVar2 + 0x20),param_1[2] - (ulonglong)uVar18
                                        ,uVar18);
          }
          else {
            uVar7 = func_0x0001807399c0();
          }
          *(undefined4 *)(lVar2 + 0x20) = uVar7;
          *(undefined4 *)((longlong)param_1 + 0x4c) = uVar7;
        }
        iVar5 = *(int *)(lVar2 + 8);
        if ((iVar5 == 0x3f47) || (iVar5 == 0x3f42)) {
          iVar6 = 0x100;
        }
        else {
          iVar6 = 0;
        }
        iVar3 = 0;
        if (iVar5 == 0x3f3f) {
          iVar3 = 0x80;
        }
        *(uint *)(param_1 + 9) =
             iVar3 + iVar6 + (-(uint)(*(int *)(lVar2 + 0xc) != 0) & 0x40) + *(int *)(lVar2 + 0x4c);
        if (((uStack_5c != 0) || (uVar18 != 0)) && (param_2 != 4)) {
          return iStackX_18;
        }
        if (iStackX_18 != 0) {
          return iStackX_18;
        }
        return -5;
      }
      *(undefined4 *)(lVar2 + 8) = 0x3f52;
code_r0x00018073b2ac:
      return -4;
    case 6:
      goto code_r0x00018073a292;
    case 7:
      goto code_r0x00018073a337;
    case 8:
      goto code_r0x00018073a3df;
    case 9:
      for (; uVar17 < 0x20; uVar17 = uVar17 + 8) {
        uVar12 = 0;
        if (uVar18 == 0) goto code_r0x00018073b30b;
        bVar9 = *pbVar24;
        uVar18 = uVar18 - 1;
        pbVar24 = pbVar24 + 1;
        uVar25 = uVar25 + ((uint)bVar9 << ((byte)uVar17 & 0x1f));
      }
      iVar5 = (uVar25 >> 8 & 0xff00) + ((uVar25 & 0xff00) + uVar25 * 0x10000) * 0x100 +
              (uVar25 >> 0x18);
      *(int *)(lVar2 + 0x20) = iVar5;
      *(int *)((longlong)param_1 + 0x4c) = iVar5;
      *(undefined4 *)(lVar2 + 8) = 0x3f3e;
      uVar25 = uVar11;
      uVar17 = uVar11;
    case 10:
      if (*(int *)(lVar2 + 0x14) == 0) {
        param_1[2] = (longlong)puVar21;
        *(uint *)(param_1 + 3) = uVar23;
        *param_1 = (longlong)pbVar24;
        *(uint *)(param_1 + 1) = uVar18;
        *(uint *)(lVar2 + 0x48) = uVar25;
        *(uint *)(lVar2 + 0x4c) = uVar17;
        return 2;
      }
      uVar7 = func_0x00018073e130(0,0,0);
      uVar19 = (ulonglong)uStackX_20;
      *(undefined4 *)(lVar2 + 0x20) = uVar7;
      *(undefined4 *)((longlong)param_1 + 0x4c) = uVar7;
      *(undefined4 *)(lVar2 + 8) = 0x3f3f;
      puVar21 = puStack_58;
code_r0x00018073a52e:
      uVar12 = uVar18;
      if (1 < param_2 - 5U) {
code_r0x00018073a53d:
        if (*(int *)(lVar2 + 0xc) == 0) {
          for (; uVar17 < 3; uVar17 = uVar17 + 8) {
            uVar12 = 0;
            if (uVar18 == 0) goto code_r0x00018073b30b;
            bVar9 = *pbVar24;
            uVar18 = uVar18 - 1;
            pbVar24 = pbVar24 + 1;
            uVar25 = uVar25 + ((uint)bVar9 << ((byte)uVar17 & 0x1f));
          }
          *(uint *)(lVar2 + 0xc) = uVar25 & 1;
          uVar12 = uVar25 >> 1 & 3;
          if (uVar12 == 0) {
            *(undefined4 *)(lVar2 + 8) = 0x3f41;
          }
          else {
            if (uVar12 != 1) {
              if (uVar12 == 2) {
                *(undefined4 *)(lVar2 + 8) = 0x3f44;
                uVar17 = uVar17 - 3;
                uVar25 = uVar25 >> 3;
              }
              else {
                if (uVar12 != 3) goto code_r0x00018073a602;
                uVar17 = uVar17 - 3;
                param_1[4] = (longlong)&UNK_180775630;
                *(undefined4 *)(lVar2 + 8) = 0x3f51;
                uVar25 = uVar25 >> 3;
              }
              break;
            }
            func_0x000180739d00(lVar2);
            *(undefined4 *)(lVar2 + 8) = 0x3f47;
            if (param_2 == 6) {
              uVar25 = uVar25 >> 3;
              uVar17 = uVar17 - 3;
              uVar12 = uVar18;
              goto code_r0x00018073b30b;
            }
          }
code_r0x00018073a602:
          uVar17 = uVar17 - 3;
          uVar25 = uVar25 >> 3;
        }
        else {
          *(undefined4 *)(lVar2 + 8) = 0x3f4e;
          uVar12 = uVar17 & 7;
          uVar17 = uVar17 - uVar12;
          uVar25 = uVar25 >> (sbyte)uVar12;
        }
        break;
      }
      goto code_r0x00018073b30b;
    case 0xb:
      goto code_r0x00018073a52e;
    case 0xc:
      goto code_r0x00018073a53d;
    case 0xd:
      uVar25 = uVar25 >> (sbyte)(uVar17 & 7);
      for (uVar17 = uVar17 - (uVar17 & 7); uVar17 < 0x20; uVar17 = uVar17 + 8) {
        uVar12 = 0;
        if (uVar18 == 0) goto code_r0x00018073b30b;
        bVar9 = *pbVar24;
        uVar18 = uVar18 - 1;
        pbVar24 = pbVar24 + 1;
        uVar25 = uVar25 + ((uint)bVar9 << ((byte)uVar17 & 0x1f));
      }
      if ((uVar25 & 0xffff) == ~uVar25 >> 0x10) {
        *(uint *)(lVar2 + 0x50) = uVar25 & 0xffff;
        *(undefined4 *)(lVar2 + 8) = 0x3f42;
        uVar12 = uVar18;
        uVar25 = uVar11;
        uVar17 = uVar11;
        if (param_2 != 6) goto code_r0x00018073a686;
        goto code_r0x00018073b30b;
      }
      param_1[4] = (longlong)&UNK_180775648;
      *(undefined4 *)(lVar2 + 8) = 0x3f51;
      break;
    case 0xe:
code_r0x00018073a686:
      *(undefined4 *)(lVar2 + 8) = 0x3f43;
    case 0xf:
      uVar12 = *(uint *)(lVar2 + 0x50);
      if (uVar12 == 0) {
        *(undefined4 *)(lVar2 + 8) = 0x3f3f;
        break;
      }
      if (uVar18 < uVar12) {
        uVar12 = uVar18;
      }
      uVar14 = (ulonglong)uVar12;
      if (uVar23 < uVar12) {
        uVar14 = uVar19 & 0xffffffff;
      }
      iVar5 = (int)uVar14;
      uVar12 = uVar18;
      if (iVar5 != 0) {
        func_0x000180746604(puVar21,pbVar24,uVar14);
        uStackX_20 = uStackX_20 - iVar5;
        uVar19 = (ulonglong)uStackX_20;
        pbVar24 = pbVar24 + uVar14;
        puStack_58 = puStack_58 + uVar14;
        uVar18 = uVar18 - iVar5;
        *(int *)(lVar2 + 0x50) = *(int *)(lVar2 + 0x50) - iVar5;
        puVar21 = puStack_58;
        break;
      }
      goto code_r0x00018073b30b;
    case 0x10:
      for (; uVar17 < 0xe; uVar17 = uVar17 + 8) {
        uVar12 = 0;
        if (uVar18 == 0) goto code_r0x00018073b30b;
        bVar9 = *pbVar24;
        uVar18 = uVar18 - 1;
        pbVar24 = pbVar24 + 1;
        uVar25 = uVar25 + ((uint)bVar9 << ((byte)uVar17 & 0x1f));
      }
      uVar17 = uVar17 - 0xe;
      uVar23 = uVar25 >> 10;
      uVar12 = (uVar25 & 0x1f) + 0x101;
      uVar11 = (uVar25 >> 5 & 0x1f) + 1;
      uVar25 = uVar25 >> 0xe;
      *(uint *)(lVar2 + 0x7c) = uVar12;
      *(uint *)(lVar2 + 0x80) = uVar11;
      *(uint *)(lVar2 + 0x78) = (uVar23 & 0xf) + 4;
      if ((uVar12 < 0x11f) && (uVar11 < 0x1f)) {
        *(undefined4 *)(lVar2 + 0x84) = 0;
        *(undefined4 *)(lVar2 + 8) = 0x3f45;
        goto code_r0x00018073a77f;
      }
      param_1[4] = (longlong)&UNK_180775668;
      *(undefined4 *)(lVar2 + 8) = 0x3f51;
      break;
    case 0x11:
code_r0x00018073a77f:
      if (*(uint *)(lVar2 + 0x84) < *(uint *)(lVar2 + 0x78)) {
        do {
          for (; uVar17 < 3; uVar17 = uVar17 + 8) {
            uVar12 = 0;
            if (uVar18 == 0) goto code_r0x00018073b30b;
            bVar9 = *pbVar24;
            uVar18 = uVar18 - 1;
            pbVar24 = pbVar24 + 1;
            uVar25 = uVar25 + ((uint)bVar9 << ((byte)uVar17 & 0x1f));
          }
          uVar17 = uVar17 - 3;
          uVar10 = (ushort)uVar25;
          uVar25 = uVar25 >> 3;
          *(ushort *)
           (lVar2 + 0x90 +
           (ulonglong)*(ushort *)(&UNK_180775580 + (ulonglong)*(uint *)(lVar2 + 0x84) * 2) * 2) =
               uVar10 & 7;
          *(int *)(lVar2 + 0x84) = *(int *)(lVar2 + 0x84) + 1;
        } while (*(uint *)(lVar2 + 0x84) < *(uint *)(lVar2 + 0x78));
      }
      uVar12 = *(uint *)(lVar2 + 0x84);
      while (uVar12 < 0x13) {
        *(undefined2 *)
         (lVar2 + 0x90 +
         (ulonglong)*(ushort *)(&UNK_180775580 + (ulonglong)*(uint *)(lVar2 + 0x84) * 2) * 2) = 0;
        *(int *)(lVar2 + 0x84) = *(int *)(lVar2 + 0x84) + 1;
        uVar12 = *(uint *)(lVar2 + 0x84);
      }
      *(longlong *)(lVar2 + 0x88) = lVar2 + 0x550;
      *(longlong *)(lVar2 + 0x60) = lVar2 + 0x550;
      *(undefined4 *)(lVar2 + 0x70) = 7;
      iStackX_18 = FUN_18073e450(0,lVar2 + 0x90,0x13,(longlong *)(lVar2 + 0x88),
                                 (undefined4 *)(lVar2 + 0x70),lVar2 + 0x310);
      uVar19 = (ulonglong)uStackX_20;
      if (iStackX_18 == 0) {
        *(undefined4 *)(lVar2 + 0x84) = 0;
        *(undefined4 *)(lVar2 + 8) = 0x3f46;
        goto code_r0x00018073a8b6;
      }
      param_1[4] = (longlong)&UNK_180775690;
      *(undefined4 *)(lVar2 + 8) = 0x3f51;
      puVar21 = puStack_58;
      break;
    case 0x12:
code_r0x00018073a8b6:
      uVar11 = *(uint *)(lVar2 + 0x84);
      puVar21 = puStack_58;
      if (uVar11 < (uint)(*(int *)(lVar2 + 0x80) + *(int *)(lVar2 + 0x7c))) {
        do {
          uStack_60 = *(uint *)(*(longlong *)(lVar2 + 0x60) +
                               (ulonglong)
                               ((1 << ((byte)*(undefined4 *)(lVar2 + 0x70) & 0x1f)) - 1U & uVar25) *
                               4);
          uVar12 = uVar17;
          if (uVar17 < (uStack_60 >> 8 & 0xff)) {
            do {
              uVar12 = 0;
              if (uVar18 == 0) goto code_r0x00018073b30b;
              uVar12 = uVar17 + 8;
              uVar18 = uVar18 - 1;
              uVar25 = uVar25 + ((uint)*pbVar24 << ((byte)uVar17 & 0x1f));
              pbVar24 = pbVar24 + 1;
              uStack_60 = *(uint *)(*(longlong *)(lVar2 + 0x60) +
                                   (ulonglong)
                                   ((1 << ((byte)*(undefined4 *)(lVar2 + 0x70) & 0x1f)) - 1U &
                                   uVar25) * 4);
              uVar17 = uVar12;
            } while (uVar12 < (uStack_60 >> 8 & 0xff));
          }
          uVar10 = (ushort)(uStack_60 >> 0x10);
          bVar9 = (byte)(uStack_60 >> 8);
          if (0xf < uVar10) {
            uVar17 = uVar12;
            if (uVar10 == 0x10) {
              for (; uVar17 < (uStack_60 >> 8 & 0xff) + 2; uVar17 = uVar17 + 8) {
                uVar12 = 0;
                if (uVar18 == 0) goto code_r0x00018073b30b;
                bVar1 = *pbVar24;
                uVar18 = uVar18 - 1;
                pbVar24 = pbVar24 + 1;
                uVar25 = uVar25 + ((uint)bVar1 << ((byte)uVar17 & 0x1f));
              }
              uVar25 = uVar25 >> (bVar9 & 0x1f);
              uVar17 = uVar17 - bVar9;
              if (uVar11 != 0) {
                iVar5 = (uVar25 & 3) + 3;
                uVar17 = uVar17 - 2;
                uVar25 = uVar25 >> 2;
                uVar20 = *(undefined2 *)(lVar2 + 0x90 + (ulonglong)(uVar11 - 1) * 2);
                goto code_r0x00018073aa7f;
              }
            }
            else {
              if (uVar10 == 0x11) {
                for (; uVar17 < bVar9 + 3; uVar17 = uVar17 + 8) {
                  uVar12 = 0;
                  if (uVar18 == 0) goto code_r0x00018073b30b;
                  bVar1 = *pbVar24;
                  uVar18 = uVar18 - 1;
                  pbVar24 = pbVar24 + 1;
                  uVar25 = uVar25 + ((uint)bVar1 << ((byte)uVar17 & 0x1f));
                }
                iVar6 = -3;
                uVar25 = uVar25 >> (bVar9 & 0x1f);
                iVar5 = (uVar25 & 7) + 3;
                uVar25 = uVar25 >> 3;
              }
              else {
                for (; uVar17 < bVar9 + 7; uVar17 = uVar17 + 8) {
                  uVar12 = 0;
                  if (uVar18 == 0) goto code_r0x00018073b30b;
                  bVar1 = *pbVar24;
                  uVar18 = uVar18 - 1;
                  pbVar24 = pbVar24 + 1;
                  uVar25 = uVar25 + ((uint)bVar1 << ((byte)uVar17 & 0x1f));
                }
                iVar6 = -7;
                uVar25 = uVar25 >> (bVar9 & 0x1f);
                iVar5 = (uVar25 & 0x7f) + 0xb;
                uVar25 = uVar25 >> 7;
              }
              uVar17 = uVar17 + (iVar6 - (uint)bVar9);
              uVar20 = 0;
code_r0x00018073aa7f:
              if (uVar11 + iVar5 <= (uint)(*(int *)(lVar2 + 0x80) + *(int *)(lVar2 + 0x7c))) {
                for (; iVar5 != 0; iVar5 = iVar5 + -1) {
                  *(undefined2 *)(lVar2 + 0x90 + (ulonglong)*(uint *)(lVar2 + 0x84) * 2) = uVar20;
                  *(int *)(lVar2 + 0x84) = *(int *)(lVar2 + 0x84) + 1;
                }
                goto code_r0x00018073aabf;
              }
            }
            param_1[4] = (longlong)&UNK_1807756b0;
            *(undefined4 *)(lVar2 + 8) = 0x3f51;
            goto code_r0x00018073a480;
          }
          *(ushort *)(lVar2 + 0x90 + (ulonglong)uVar11 * 2) = uVar10;
          uVar25 = uVar25 >> (bVar9 & 0x1f);
          uVar17 = uVar12 - (uStack_60 >> 8 & 0xff);
          *(int *)(lVar2 + 0x84) = *(int *)(lVar2 + 0x84) + 1;
code_r0x00018073aabf:
          uVar11 = *(uint *)(lVar2 + 0x84);
        } while (uVar11 < (uint)(*(int *)(lVar2 + 0x80) + *(int *)(lVar2 + 0x7c)));
      }
      if (*(int *)(lVar2 + 8) != 0x3f51) {
        if (*(short *)(lVar2 + 0x290) != 0) {
          *(undefined4 *)(lVar2 + 0x70) = 9;
          *(longlong *)(lVar2 + 0x88) = lVar2 + 0x550;
          *(longlong *)(lVar2 + 0x60) = lVar2 + 0x550;
          iStackX_18 = FUN_18073e450(1,lVar2 + 0x90,*(undefined4 *)(lVar2 + 0x7c),lVar2 + 0x88,
                                     (undefined4 *)(lVar2 + 0x70),lVar2 + 0x310);
          if (iStackX_18 == 0) {
            *(undefined8 *)(lVar2 + 0x68) = *(undefined8 *)(lVar2 + 0x88);
            *(undefined4 *)(lVar2 + 0x74) = 6;
            iStackX_18 = FUN_18073e450(2,(ulonglong)*(uint *)(lVar2 + 0x7c) * 2 + 0x90 + lVar2,
                                       *(undefined4 *)(lVar2 + 0x80),lVar2 + 0x88,
                                       (undefined4 *)(lVar2 + 0x74),lVar2 + 0x310);
            if (iStackX_18 == 0) {
              *(undefined4 *)(lVar2 + 8) = 0x3f47;
              puVar21 = puStack_58;
              uVar12 = uVar18;
              uVar23 = uStackX_20;
              if (param_2 != 6) goto code_r0x00018073ac10;
              goto code_r0x00018073b30b;
            }
            puVar8 = &UNK_180775718;
          }
          else {
            puVar8 = &UNK_1807756f8;
          }
          param_1[4] = (longlong)puVar8;
          *(undefined4 *)(lVar2 + 8) = 0x3f51;
          goto code_r0x00018073a478;
        }
        param_1[4] = (longlong)&UNK_1807756d0;
        *(undefined4 *)(lVar2 + 8) = 0x3f51;
      }
      break;
    case 0x13:
code_r0x00018073ac10:
      *(undefined4 *)(lVar2 + 8) = 0x3f48;
    case 0x14:
      if ((5 < uVar18) && (0x101 < uVar23)) {
        param_1[2] = (longlong)puVar21;
        *(uint *)(param_1 + 3) = uVar23;
        *param_1 = (longlong)pbVar24;
        *(uint *)(param_1 + 1) = uVar18;
        *(uint *)(lVar2 + 0x48) = uVar25;
        *(uint *)(lVar2 + 0x4c) = uVar17;
        FUN_18073e890(param_1,uStack_64);
        puStack_58 = (undefined1 *)param_1[2];
        uStackX_20 = *(uint *)(param_1 + 3);
        uVar19 = (ulonglong)uStackX_20;
        pbVar24 = (byte *)*param_1;
        uVar18 = *(uint *)(param_1 + 1);
        uVar17 = *(uint *)(lVar2 + 0x4c);
        puVar21 = puStack_58;
        uVar25 = *(uint *)(lVar2 + 0x48);
        if (*(int *)(lVar2 + 8) == 0x3f3f) {
          *(undefined4 *)(lVar2 + 0x1be4) = 0xffffffff;
        }
        break;
      }
      *(undefined4 *)(lVar2 + 0x1be4) = 0;
      uVar11 = *(uint *)(*(longlong *)(lVar2 + 0x60) +
                        (ulonglong)
                        ((1 << ((byte)*(undefined4 *)(lVar2 + 0x70) & 0x1f)) - 1U & uVar25) * 4);
      if (uVar17 < (uVar11 >> 8 & 0xff)) {
        do {
          uVar12 = 0;
          if (uVar18 == 0) goto code_r0x00018073b30b;
          uVar12 = uVar17 + 8;
          uVar18 = uVar18 - 1;
          uVar25 = uVar25 + ((uint)*pbVar24 << ((byte)uVar17 & 0x1f));
          pbVar24 = pbVar24 + 1;
          uVar11 = *(uint *)(*(longlong *)(lVar2 + 0x60) +
                            (ulonglong)
                            ((1 << ((byte)*(undefined4 *)(lVar2 + 0x70) & 0x1f)) - 1U & uVar25) * 4)
          ;
          uVar17 = uVar12;
        } while (uVar12 < (uVar11 >> 8 & 0xff));
      }
      cVar4 = (char)uVar11;
      uVar12 = uVar11;
      if ((cVar4 != '\0') && ((uVar11 & 0xf0) == 0)) {
        bVar9 = (byte)(uVar11 >> 8);
        uVar12 = *(uint *)(*(longlong *)(lVar2 + 0x60) +
                          (ulonglong)
                          ((((1 << (cVar4 + bVar9 & 0x1f)) - 1U & uVar25) >> (bVar9 & 0x1f)) +
                          (uVar11 >> 0x10)) * 4);
        uStack_60 = uVar11;
        if (uVar17 < (uVar12 >> 8 & 0xff) + (uVar11 >> 8 & 0xff)) {
          do {
            uVar12 = 0;
            if (uVar18 == 0) goto code_r0x00018073b30b;
            uVar25 = uVar25 + ((uint)*pbVar24 << ((byte)uVar17 & 0x1f));
            uVar17 = uVar17 + 8;
            uVar18 = uVar18 - 1;
            pbVar24 = pbVar24 + 1;
            uVar12 = *(uint *)(*(longlong *)(lVar2 + 0x60) +
                              (ulonglong)
                              ((((1 << (cVar4 + bVar9 & 0x1f)) - 1U & uVar25) >> (bVar9 & 0x1f)) +
                              (uVar11 >> 0x10)) * 4);
          } while (uVar17 < (uVar12 >> 8 & 0xff) + (uint)bVar9);
        }
        uVar25 = uVar25 >> (bVar9 & 0x1f);
        uVar17 = uVar17 - bVar9;
        *(uint *)(lVar2 + 0x1be4) = (uint)bVar9;
      }
      uVar11 = uVar12 >> 8 & 0xff;
      *(int *)(lVar2 + 0x1be4) = *(int *)(lVar2 + 0x1be4) + uVar11;
      uVar25 = uVar25 >> ((byte)(uVar12 >> 8) & 0x1f);
      uVar17 = uVar17 - uVar11;
      *(uint *)(lVar2 + 0x50) = uVar12 >> 0x10;
      if ((char)uVar12 != '\0') {
        if ((uVar12 & 0x20) != 0) {
          *(undefined4 *)(lVar2 + 0x1be4) = 0xffffffff;
          goto code_r0x00018073a470;
        }
        if ((uVar12 & 0x40) != 0) {
          param_1[4] = (longlong)&UNK_180775730;
          *(undefined4 *)(lVar2 + 8) = 0x3f51;
          goto code_r0x00018073a478;
        }
        *(undefined4 *)(lVar2 + 8) = 0x3f49;
        *(uint *)(lVar2 + 0x58) = uVar12 & 0xf;
code_r0x00018073ae30:
        uVar11 = *(uint *)(lVar2 + 0x58);
        if (uVar11 != 0) {
          for (; uVar17 < uVar11; uVar17 = uVar17 + 8) {
            uVar12 = 0;
            if (uVar18 == 0) goto code_r0x00018073b30b;
            bVar9 = *pbVar24;
            uVar18 = uVar18 - 1;
            pbVar24 = pbVar24 + 1;
            uVar25 = uVar25 + ((uint)bVar9 << ((byte)uVar17 & 0x1f));
          }
          uVar17 = uVar17 - uVar11;
          uVar12 = (1 << ((byte)uVar11 & 0x1f)) - 1U & uVar25;
          uVar25 = uVar25 >> ((byte)uVar11 & 0x1f);
          *(int *)(lVar2 + 0x50) = *(int *)(lVar2 + 0x50) + uVar12;
          *(int *)(lVar2 + 0x1be4) = *(int *)(lVar2 + 0x1be4) + uVar11;
        }
        *(undefined4 *)(lVar2 + 8) = 0x3f4a;
        *(undefined4 *)(lVar2 + 0x1be8) = *(undefined4 *)(lVar2 + 0x50);
code_r0x00018073ae94:
        uVar11 = *(uint *)(*(longlong *)(lVar2 + 0x68) +
                          (ulonglong)
                          ((1 << ((byte)*(undefined4 *)(lVar2 + 0x74) & 0x1f)) - 1U & uVar25) * 4);
        if (uVar17 < (uVar11 >> 8 & 0xff)) {
          do {
            uVar12 = 0;
            if (uVar18 == 0) goto code_r0x00018073b30b;
            uVar12 = uVar17 + 8;
            uVar18 = uVar18 - 1;
            uVar25 = uVar25 + ((uint)*pbVar24 << ((byte)uVar17 & 0x1f));
            pbVar24 = pbVar24 + 1;
            uVar11 = *(uint *)(*(longlong *)(lVar2 + 0x68) +
                              (ulonglong)
                              ((1 << ((byte)*(undefined4 *)(lVar2 + 0x74) & 0x1f)) - 1U & uVar25) *
                              4);
            uVar17 = uVar12;
          } while (uVar12 < (uVar11 >> 8 & 0xff));
        }
        uVar12 = uVar11;
        if ((uVar11 & 0xf0) == 0) {
          bVar9 = (byte)(uVar11 >> 8);
          uVar12 = *(uint *)(*(longlong *)(lVar2 + 0x68) +
                            (ulonglong)
                            ((((1 << ((char)uVar11 + bVar9 & 0x1f)) - 1U & uVar25) >> (bVar9 & 0x1f)
                             ) + (uVar11 >> 0x10)) * 4);
          uStack_60 = uVar11;
          if (uVar17 < (uVar12 >> 8 & 0xff) + (uVar11 >> 8 & 0xff)) {
            do {
              uVar12 = 0;
              if (uVar18 == 0) goto code_r0x00018073b30b;
              uVar25 = uVar25 + ((uint)*pbVar24 << ((byte)uVar17 & 0x1f));
              uVar17 = uVar17 + 8;
              uVar18 = uVar18 - 1;
              pbVar24 = pbVar24 + 1;
              uVar12 = *(uint *)(*(longlong *)(lVar2 + 0x68) +
                                (ulonglong)
                                ((((1 << ((char)uVar11 + bVar9 & 0x1f)) - 1U & uVar25) >>
                                 (bVar9 & 0x1f)) + (uVar11 >> 0x10)) * 4);
            } while (uVar17 < (uVar12 >> 8 & 0xff) + (uint)bVar9);
          }
          uVar25 = uVar25 >> (bVar9 & 0x1f);
          uVar17 = uVar17 - bVar9;
          *(int *)(lVar2 + 0x1be4) = *(int *)(lVar2 + 0x1be4) + (uint)bVar9;
        }
        uVar19 = (ulonglong)uStackX_20;
        uVar11 = uVar12 >> 8 & 0xff;
        *(int *)(lVar2 + 0x1be4) = *(int *)(lVar2 + 0x1be4) + uVar11;
        uVar25 = uVar25 >> ((byte)(uVar12 >> 8) & 0x1f);
        uVar17 = uVar17 - uVar11;
        puVar21 = puStack_58;
        if ((uVar12 & 0x40) != 0) {
          param_1[4] = (longlong)&UNK_180775750;
          *(undefined4 *)(lVar2 + 8) = 0x3f51;
          break;
        }
        *(undefined4 *)(lVar2 + 8) = 0x3f4b;
        *(uint *)(lVar2 + 0x54) = uVar12 >> 0x10;
        *(uint *)(lVar2 + 0x58) = uVar12 & 0xf;
code_r0x00018073b021:
        uVar11 = *(uint *)(lVar2 + 0x58);
        if (uVar11 != 0) {
          for (; uVar17 < uVar11; uVar17 = uVar17 + 8) {
            uVar12 = 0;
            if (uVar18 == 0) goto code_r0x00018073b30b;
            bVar9 = *pbVar24;
            uVar18 = uVar18 - 1;
            pbVar24 = pbVar24 + 1;
            uVar25 = uVar25 + ((uint)bVar9 << ((byte)uVar17 & 0x1f));
          }
          uVar17 = uVar17 - uVar11;
          uVar12 = (1 << ((byte)uVar11 & 0x1f)) - 1U & uVar25;
          uVar25 = uVar25 >> ((byte)uVar11 & 0x1f);
          *(int *)(lVar2 + 0x54) = *(int *)(lVar2 + 0x54) + uVar12;
          *(int *)(lVar2 + 0x1be4) = *(int *)(lVar2 + 0x1be4) + uVar11;
        }
        *(undefined4 *)(lVar2 + 8) = 0x3f4c;
code_r0x00018073b075:
        uVar11 = (uint)uVar19;
        uVar12 = uVar18;
        if (uVar11 != 0) {
          uVar12 = *(uint *)(lVar2 + 0x54);
          if (uStack_64 - uVar11 < uVar12) {
            uVar12 = uVar12 - (uStack_64 - uVar11);
            if ((*(uint *)(lVar2 + 0x38) < uVar12) && (*(int *)(lVar2 + 0x1be0) != 0)) {
              param_1[4] = (longlong)&UNK_180775768;
              *(undefined4 *)(lVar2 + 8) = 0x3f51;
              break;
            }
            uVar15 = *(uint *)(lVar2 + 0x3c);
            if (uVar15 < uVar12) {
              uVar12 = uVar12 - uVar15;
              uVar15 = *(int *)(lVar2 + 0x34) - uVar12;
            }
            else {
              uVar15 = uVar15 - uVar12;
            }
            uVar23 = *(uint *)(lVar2 + 0x50);
            lVar16 = (ulonglong)uVar15 + *(longlong *)(lVar2 + 0x40);
            if (uVar23 < uVar12) goto code_r0x00018073b0e4;
          }
          else {
            lVar16 = (longlong)puVar21 - (ulonglong)uVar12;
            uVar23 = *(uint *)(lVar2 + 0x50);
code_r0x00018073b0e4:
            uVar12 = uVar23;
            uVar23 = uVar12;
          }
          uVar14 = (ulonglong)uVar12;
          if (uVar11 < uVar12) {
            uVar14 = uVar19 & 0xffffffff;
          }
          uStackX_20 = uVar11 - (int)uVar14;
          uVar19 = (ulonglong)uStackX_20;
          *(uint *)(lVar2 + 0x50) = uVar23 - (int)uVar14;
          puVar22 = puVar21;
          do {
            puStack_58 = puVar22 + 1;
            *puVar22 = puVar22[lVar16 - (longlong)puVar21];
            uVar12 = (int)uVar14 - 1;
            uVar14 = (ulonglong)uVar12;
            puVar22 = puStack_58;
          } while (uVar12 != 0);
          puVar21 = puStack_58;
          if (*(int *)(lVar2 + 0x50) == 0) {
            *(undefined4 *)(lVar2 + 8) = 0x3f48;
          }
          break;
        }
        goto code_r0x00018073b30b;
      }
      *(undefined4 *)(lVar2 + 8) = 0x3f4d;
      goto code_r0x00018073a478;
    case 0x15:
      goto code_r0x00018073ae30;
    case 0x16:
      goto code_r0x00018073ae94;
    case 0x17:
      goto code_r0x00018073b021;
    case 0x18:
      goto code_r0x00018073b075;
    case 0x19:
      if (uVar23 == 0) goto code_r0x00018073b30b;
      puStack_58 = puVar21 + 1;
      uStackX_20 = uVar23 - 1;
      uVar19 = (ulonglong)uStackX_20;
      *puVar21 = *(undefined1 *)(lVar2 + 0x50);
      *(undefined4 *)(lVar2 + 8) = 0x3f48;
      puVar21 = puStack_58;
      break;
    case 0x1a:
      uVar12 = uVar25;
      uVar15 = uVar17;
      if (*(int *)(lVar2 + 0x10) != 0) {
        for (; uVar17 < 0x20; uVar17 = uVar17 + 8) {
          uVar12 = 0;
          if (uVar18 == 0) goto code_r0x00018073b30b;
          bVar9 = *pbVar24;
          uVar18 = uVar18 - 1;
          pbVar24 = pbVar24 + 1;
          uVar25 = uVar25 + ((uint)bVar9 << ((byte)uVar17 & 0x1f));
        }
        uVar23 = uStack_64 - uVar23;
        *(int *)((longlong)param_1 + 0x1c) = *(int *)((longlong)param_1 + 0x1c) + uVar23;
        *(int *)(lVar2 + 0x24) = *(int *)(lVar2 + 0x24) + uVar23;
        if (((*(byte *)(lVar2 + 0x10) & 4) != 0) && (uVar23 != 0)) {
          if (*(int *)(lVar2 + 0x18) == 0) {
            uVar7 = func_0x00018073e130(*(undefined4 *)(lVar2 + 0x20),
                                        (longlong)puVar21 - (ulonglong)uVar23,uVar23);
          }
          else {
            uVar7 = func_0x0001807399c0();
          }
          uVar19 = (ulonglong)uStackX_20;
          *(undefined4 *)(lVar2 + 0x20) = uVar7;
          *(undefined4 *)((longlong)param_1 + 0x4c) = uVar7;
          puVar21 = puStack_58;
        }
        uStack_64 = (uint)uVar19;
        uVar12 = uVar11;
        uVar15 = uVar11;
        if ((*(byte *)(lVar2 + 0x10) & 4) != 0) {
          uVar23 = uVar25;
          if (*(int *)(lVar2 + 0x18) == 0) {
            uVar23 = ((uVar25 & 0xff00) + uVar25 * 0x10000) * 0x100 + (uVar25 >> 8 & 0xff00) +
                     (uVar25 >> 0x18);
          }
          if (uVar23 != *(uint *)(lVar2 + 0x20)) {
            param_1[4] = (longlong)&UNK_180775788;
            *(undefined4 *)(lVar2 + 8) = 0x3f51;
            break;
          }
        }
      }
      uVar17 = uVar15;
      uVar25 = uVar12;
      *(undefined4 *)(lVar2 + 8) = 0x3f4f;
    case 0x1b:
      uVar12 = uVar25;
      uVar23 = uVar17;
      if ((*(int *)(lVar2 + 0x10) != 0) && (*(int *)(lVar2 + 0x18) != 0)) {
        for (; uVar17 < 0x20; uVar17 = uVar17 + 8) {
          uVar12 = 0;
          if (uVar18 == 0) goto code_r0x00018073b30b;
          bVar9 = *pbVar24;
          uVar18 = uVar18 - 1;
          pbVar24 = pbVar24 + 1;
          uVar25 = uVar25 + ((uint)bVar9 << ((byte)uVar17 & 0x1f));
        }
        uVar12 = uVar11;
        uVar23 = uVar11;
        if (uVar25 != *(uint *)(lVar2 + 0x24)) {
          param_1[4] = (longlong)&UNK_1807757a0;
          *(undefined4 *)(lVar2 + 8) = 0x3f51;
          break;
        }
      }
      uVar17 = uVar23;
      uVar25 = uVar12;
      *(undefined4 *)(lVar2 + 8) = 0x3f50;
code_r0x00018073b2e5:
      iStackX_18 = 1;
      uVar12 = uVar18;
      goto code_r0x00018073b30b;
    case 0x1c:
      goto code_r0x00018073b2e5;
    case 0x1d:
      iStackX_18 = -3;
      goto code_r0x00018073b30b;
    case 0x1e:
      goto code_r0x00018073b2ac;
    }
code_r0x00018073a480:
    iVar5 = *(int *)(lVar2 + 8);
  } while( true );
}

