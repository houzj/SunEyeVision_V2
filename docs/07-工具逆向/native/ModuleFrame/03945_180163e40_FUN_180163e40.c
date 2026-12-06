
int FUN_180163e40(longlong *param_1,int param_2)

{
  byte bVar1;
  longlong lVar2;
  int iVar3;
  char cVar4;
  int iVar5;
  int iVar6;
  undefined4 uVar7;
  char *pcVar8;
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
  size_t _Size;
  byte *_Src;
  uint uVar24;
  int local_res18;
  uint local_res20;
  undefined2 local_68;
  undefined1 local_66;
  undefined1 local_65;
  uint local_64;
  uint local_60;
  uint local_5c;
  undefined1 *local_58;
  
  plVar13 = param_1;
  iVar5 = FUN_1801658a0();
  if (((iVar5 != 0) || (plVar13[2] == 0)) || ((*plVar13 == 0 && ((int)plVar13[1] != 0)))) {
    return -2;
  }
  lVar2 = plVar13[5];
  if (*(int *)(lVar2 + 8) == 0x3f3f) {
    *(undefined4 *)(lVar2 + 8) = 0x3f40;
  }
  local_res20 = *(uint *)(plVar13 + 3);
  uVar19 = (ulonglong)local_res20;
  iVar5 = *(int *)(lVar2 + 8);
  puVar21 = (undefined1 *)plVar13[2];
  uVar18 = *(uint *)(plVar13 + 1);
  _Src = (byte *)*plVar13;
  uVar24 = *(uint *)(lVar2 + 0x48);
  uVar17 = *(uint *)(lVar2 + 0x4c);
  local_res18 = 0;
  local_64 = local_res20;
  local_58 = puVar21;
  local_5c = uVar18;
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
        if (uVar18 == 0) goto LAB_18016541b;
        bVar9 = *_Src;
        uVar18 = uVar18 - 1;
        _Src = _Src + 1;
        uVar24 = uVar24 + ((uint)bVar9 << ((byte)uVar17 & 0x1f));
      }
      if (((*(uint *)(lVar2 + 0x10) & 2) == 0) || (uVar24 != 0x8b1f)) {
        *(undefined4 *)(lVar2 + 0x18) = 0;
        if (*(longlong *)(lVar2 + 0x28) != 0) {
          *(undefined4 *)(*(longlong *)(lVar2 + 0x28) + 0x40) = 0xffffffff;
        }
        if (((*(byte *)(lVar2 + 0x10) & 1) == 0) ||
           (uVar12 = (uVar24 & 0xff) * 0x100 + (uVar24 >> 8), uVar12 != (uVar12 / 0x1f) * 0x1f)) {
          param_1[4] = (longlong)"incorrect header check";
          *(undefined4 *)(lVar2 + 8) = 0x3f51;
        }
        else {
          if (((byte)uVar24 & 0xf) != 8) goto LAB_180164008;
          uVar17 = uVar17 - 4;
          uVar12 = (uVar24 >> 4 & 0xf) + 8;
          if (*(int *)(lVar2 + 0x30) == 0) {
            *(uint *)(lVar2 + 0x30) = uVar12;
          }
          if ((uVar12 < 0x10) && (uVar12 <= *(uint *)(lVar2 + 0x30))) {
            *(int *)(lVar2 + 0x1c) = 1 << (sbyte)uVar12;
            uVar7 = FUN_1801659e0(0,0,0);
            *(undefined4 *)(lVar2 + 0x20) = uVar7;
            *(undefined4 *)((longlong)param_1 + 0x4c) = uVar7;
            uVar17 = 0;
            *(uint *)(lVar2 + 8) = ~(uVar24 >> 0xc) & 2 | 0x3f3d;
            uVar24 = 0;
            goto LAB_180164588;
          }
          param_1[4] = (longlong)"invalid window size";
          *(undefined4 *)(lVar2 + 8) = 0x3f51;
          uVar24 = uVar24 >> 4;
        }
        break;
      }
      if (*(int *)(lVar2 + 0x30) == 0) {
        *(undefined4 *)(lVar2 + 0x30) = 0xf;
      }
      uVar7 = FUN_180161270(0,0,0);
      *(undefined4 *)(lVar2 + 0x20) = uVar7;
      local_68 = 0x8b1f;
      uVar7 = FUN_180161270(*(undefined4 *)(lVar2 + 0x20),&local_68,2);
      uVar24 = 0;
      uVar17 = 0;
      *(undefined4 *)(lVar2 + 0x20) = uVar7;
      *(undefined4 *)(lVar2 + 8) = 0x3f35;
      goto LAB_180164588;
    case 1:
      for (; uVar17 < 0x10; uVar17 = uVar17 + 8) {
        if (uVar18 == 0) {
          uVar12 = 0;
          goto LAB_18016541b;
        }
        bVar9 = *_Src;
        uVar18 = uVar18 - 1;
        _Src = _Src + 1;
        uVar24 = uVar24 + ((uint)bVar9 << ((byte)uVar17 & 0x1f));
      }
      *(uint *)(lVar2 + 0x18) = uVar24;
      if ((char)uVar24 == '\b') {
        if ((uVar24 & 0xe000) == 0) {
          if (*(uint **)(lVar2 + 0x28) != (uint *)0x0) {
            **(uint **)(lVar2 + 0x28) = uVar24 >> 8 & 1;
          }
          if (((*(uint *)(lVar2 + 0x18) & 0x200) != 0) && ((*(byte *)(lVar2 + 0x10) & 4) != 0)) {
            local_68 = (undefined2)uVar24;
            uVar7 = FUN_180161270(*(undefined4 *)(lVar2 + 0x20),&local_68,2);
            *(undefined4 *)(lVar2 + 0x20) = uVar7;
          }
          *(undefined4 *)(lVar2 + 8) = 0x3f36;
          uVar24 = uVar11;
          uVar17 = uVar11;
          do {
            uVar12 = 0;
            if (uVar18 == 0) goto LAB_18016541b;
            bVar9 = *_Src;
            uVar12 = uVar17 + 8;
            uVar18 = uVar18 - 1;
            _Src = _Src + 1;
            uVar24 = uVar24 + ((uint)bVar9 << ((byte)uVar17 & 0x1f));
joined_r0x00018016416a:
            uVar17 = uVar12;
          } while (uVar12 < 0x20);
          if (*(longlong *)(lVar2 + 0x28) != 0) {
            *(uint *)(*(longlong *)(lVar2 + 0x28) + 4) = uVar24;
          }
          if (((*(uint *)(lVar2 + 0x18) & 0x200) != 0) && ((*(byte *)(lVar2 + 0x10) & 4) != 0)) {
            local_68 = (undefined2)uVar24;
            local_65 = (undefined1)(uVar24 >> 0x18);
            local_66 = (undefined1)(uVar24 >> 0x10);
            uVar7 = FUN_180161270(*(undefined4 *)(lVar2 + 0x20),&local_68,4);
            *(undefined4 *)(lVar2 + 0x20) = uVar7;
          }
          *(undefined4 *)(lVar2 + 8) = 0x3f37;
          uVar24 = uVar11;
          uVar17 = uVar11;
          do {
            uVar12 = 0;
            if (uVar18 == 0) goto LAB_18016541b;
            bVar9 = *_Src;
            uVar12 = uVar17 + 8;
            uVar18 = uVar18 - 1;
            _Src = _Src + 1;
            uVar24 = uVar24 + ((uint)bVar9 << ((byte)uVar17 & 0x1f));
joined_r0x0001801641f6:
            uVar17 = uVar12;
          } while (uVar12 < 0x10);
          if (*(longlong *)(lVar2 + 0x28) != 0) {
            *(uint *)(*(longlong *)(lVar2 + 0x28) + 8) = uVar24 & 0xff;
            *(uint *)(*(longlong *)(lVar2 + 0x28) + 0xc) = uVar24 >> 8;
          }
          if (((*(uint *)(lVar2 + 0x18) & 0x200) != 0) && ((*(byte *)(lVar2 + 0x10) & 4) != 0)) {
            local_68 = (undefined2)uVar24;
            uVar7 = FUN_180161270(*(undefined4 *)(lVar2 + 0x20),&local_68,2);
            *(undefined4 *)(lVar2 + 0x20) = uVar7;
          }
          *(undefined4 *)(lVar2 + 8) = 0x3f38;
          uVar24 = uVar11;
          uVar17 = uVar11;
          goto switchD_180163f1b_caseD_4;
        }
        param_1[4] = (longlong)"unknown header flags set";
        *(undefined4 *)(lVar2 + 8) = 0x3f51;
      }
      else {
LAB_180164008:
        param_1[4] = (longlong)"unknown compression method";
        *(undefined4 *)(lVar2 + 8) = 0x3f51;
      }
      break;
    case 2:
      uVar12 = uVar17;
      goto joined_r0x00018016416a;
    case 3:
      uVar12 = uVar17;
      goto joined_r0x0001801641f6;
    case 4:
switchD_180163f1b_caseD_4:
      if ((*(uint *)(lVar2 + 0x18) & 0x400) == 0) {
        uVar11 = uVar24;
        if (*(longlong *)(lVar2 + 0x28) != 0) {
          *(undefined8 *)(*(longlong *)(lVar2 + 0x28) + 0x10) = 0;
        }
      }
      else {
        for (; uVar17 < 0x10; uVar17 = uVar17 + 8) {
          uVar12 = 0;
          if (uVar18 == 0) goto LAB_18016541b;
          bVar9 = *_Src;
          uVar18 = uVar18 - 1;
          _Src = _Src + 1;
          uVar24 = uVar24 + ((uint)bVar9 << ((byte)uVar17 & 0x1f));
        }
        *(uint *)(lVar2 + 0x50) = uVar24;
        if (*(longlong *)(lVar2 + 0x28) != 0) {
          *(uint *)(*(longlong *)(lVar2 + 0x28) + 0x18) = uVar24;
        }
        uVar17 = uVar11;
        if (((*(uint *)(lVar2 + 0x18) & 0x200) != 0) && ((*(byte *)(lVar2 + 0x10) & 4) != 0)) {
          local_68 = (undefined2)uVar24;
          uVar7 = FUN_180161270(*(undefined4 *)(lVar2 + 0x20),&local_68,2);
          *(undefined4 *)(lVar2 + 0x20) = uVar7;
        }
      }
      uVar24 = uVar11;
      *(undefined4 *)(lVar2 + 8) = 0x3f39;
    case 5:
      if ((*(uint *)(lVar2 + 0x18) & 0x400) == 0) {
LAB_180164396:
        *(undefined4 *)(lVar2 + 0x50) = 0;
        *(undefined4 *)(lVar2 + 8) = 0x3f3a;
switchD_180163f1b_caseD_6:
        if ((*(uint *)(lVar2 + 0x18) & 0x800) == 0) {
          if (*(longlong *)(lVar2 + 0x28) != 0) {
            *(undefined8 *)(*(longlong *)(lVar2 + 0x28) + 0x20) = 0;
          }
LAB_18016443b:
          *(undefined4 *)(lVar2 + 0x50) = 0;
          *(undefined4 *)(lVar2 + 8) = 0x3f3b;
switchD_180163f1b_caseD_7:
          uVar19 = 0;
          if ((*(uint *)(lVar2 + 0x18) & 0x1000) == 0) {
            if (*(longlong *)(lVar2 + 0x28) != 0) {
              *(undefined8 *)(*(longlong *)(lVar2 + 0x28) + 0x30) = 0;
            }
LAB_1801644db:
            uVar19 = (ulonglong)local_res20;
            *(undefined4 *)(lVar2 + 8) = 0x3f3c;
            puVar21 = local_58;
switchD_180163f1b_caseD_8:
            if ((*(uint *)(lVar2 + 0x18) & 0x200) != 0) {
              for (; uVar17 < 0x10; uVar17 = uVar17 + 8) {
                uVar12 = 0;
                if (uVar18 == 0) goto LAB_18016541b;
                bVar9 = *_Src;
                uVar18 = uVar18 - 1;
                _Src = _Src + 1;
                uVar24 = uVar24 + ((uint)bVar9 << ((byte)uVar17 & 0x1f));
              }
              if (((*(byte *)(lVar2 + 0x10) & 4) != 0) && (uVar24 != *(ushort *)(lVar2 + 0x20))) {
                param_1[4] = (longlong)"header crc mismatch";
                *(undefined4 *)(lVar2 + 8) = 0x3f51;
                break;
              }
              uVar24 = 0;
              uVar17 = uVar24;
            }
            if (*(longlong *)(lVar2 + 0x28) != 0) {
              *(uint *)(*(longlong *)(lVar2 + 0x28) + 0x3c) = *(int *)(lVar2 + 0x18) >> 9 & 1;
              *(undefined4 *)(*(longlong *)(lVar2 + 0x28) + 0x40) = 1;
            }
            uVar7 = FUN_180161270(0,0,0);
            *(undefined4 *)(lVar2 + 0x20) = uVar7;
            *(undefined4 *)((longlong)param_1 + 0x4c) = uVar7;
LAB_180164580:
            *(undefined4 *)(lVar2 + 8) = 0x3f3f;
LAB_180164588:
            uVar19 = (ulonglong)local_res20;
            puVar21 = local_58;
            break;
          }
          uVar12 = uVar18;
          if (uVar18 != 0) {
            do {
              uVar12 = (int)uVar19 + 1;
              uVar14 = (ulonglong)uVar12;
              bVar9 = _Src[uVar19];
              lVar16 = *(longlong *)(lVar2 + 0x28);
              if (((lVar16 != 0) && (*(longlong *)(lVar16 + 0x30) != 0)) &&
                 (*(uint *)(lVar2 + 0x50) < *(uint *)(lVar16 + 0x38))) {
                *(byte *)((ulonglong)*(uint *)(lVar2 + 0x50) + *(longlong *)(lVar16 + 0x30)) = bVar9
                ;
                *(int *)(lVar2 + 0x50) = *(int *)(lVar2 + 0x50) + 1;
              }
            } while ((bVar9 != 0) && (uVar19 = uVar14, uVar12 < uVar18));
            if (((*(uint *)(lVar2 + 0x18) & 0x200) != 0) && ((*(byte *)(lVar2 + 0x10) & 4) != 0)) {
              uVar7 = FUN_180161270(*(undefined4 *)(lVar2 + 0x20),_Src,uVar14);
              *(undefined4 *)(lVar2 + 0x20) = uVar7;
            }
            uVar18 = uVar18 - uVar12;
            _Src = _Src + uVar14;
            uVar12 = uVar18;
            if (bVar9 == 0) goto LAB_1801644db;
          }
        }
        else {
          uVar12 = uVar18;
          if (uVar18 != 0) {
            do {
              uVar12 = (int)uVar14 + 1;
              uVar19 = (ulonglong)uVar12;
              bVar9 = _Src[uVar14];
              lVar16 = *(longlong *)(lVar2 + 0x28);
              if (((lVar16 != 0) && (*(longlong *)(lVar16 + 0x20) != 0)) &&
                 (*(uint *)(lVar2 + 0x50) < *(uint *)(lVar16 + 0x28))) {
                *(byte *)((ulonglong)*(uint *)(lVar2 + 0x50) + *(longlong *)(lVar16 + 0x20)) = bVar9
                ;
                *(int *)(lVar2 + 0x50) = *(int *)(lVar2 + 0x50) + 1;
              }
            } while ((bVar9 != 0) && (uVar14 = uVar19, uVar12 < uVar18));
            if (((*(uint *)(lVar2 + 0x18) & 0x200) != 0) && ((*(byte *)(lVar2 + 0x10) & 4) != 0)) {
              uVar7 = FUN_180161270(*(undefined4 *)(lVar2 + 0x20),_Src,uVar19);
              *(undefined4 *)(lVar2 + 0x20) = uVar7;
            }
            uVar12 = uVar18 - uVar12;
            _Src = _Src + uVar19;
            uVar18 = uVar12;
            if (bVar9 == 0) goto LAB_18016443b;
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
            memcpy((void *)((ulonglong)uVar11 + *(longlong *)(lVar16 + 0x10)),_Src,(ulonglong)uVar12
                  );
          }
          if (((*(uint *)(lVar2 + 0x18) & 0x200) != 0) && ((*(byte *)(lVar2 + 0x10) & 4) != 0)) {
            uVar7 = FUN_180161270(*(undefined4 *)(lVar2 + 0x20),_Src,uVar23);
            *(undefined4 *)(lVar2 + 0x20) = uVar7;
          }
          uVar12 = uVar18 - uVar23;
          _Src = _Src + uVar23;
          *(int *)(lVar2 + 0x50) = *(int *)(lVar2 + 0x50) - uVar23;
        }
        uVar18 = uVar12;
        if (*(int *)(lVar2 + 0x50) == 0) goto LAB_180164396;
      }
LAB_18016541b:
      uVar18 = local_64;
      param_1[2] = (longlong)local_58;
      *param_1 = (longlong)_Src;
      *(uint *)(param_1 + 3) = local_res20;
      *(uint *)(param_1 + 1) = uVar12;
      *(uint *)(lVar2 + 0x4c) = uVar17;
      *(uint *)(lVar2 + 0x48) = uVar24;
      if (((*(int *)(lVar2 + 0x34) == 0) &&
          (((local_64 == *(uint *)(param_1 + 3) || (0x3f50 < *(int *)(lVar2 + 8))) ||
           ((0x3f4d < *(int *)(lVar2 + 8) && (param_2 == 4)))))) ||
         (iVar5 = FUN_1801658e0(param_1,param_1[2],local_64 - (int)param_1[3]), iVar5 == 0)) {
        uVar18 = uVar18 - (int)param_1[3];
        local_5c = local_5c - (int)param_1[1];
        *(int *)((longlong)param_1 + 0x1c) = *(int *)((longlong)param_1 + 0x1c) + uVar18;
        *(int *)((longlong)param_1 + 0xc) = *(int *)((longlong)param_1 + 0xc) + local_5c;
        *(int *)(lVar2 + 0x24) = *(int *)(lVar2 + 0x24) + uVar18;
        if (((*(byte *)(lVar2 + 0x10) & 4) != 0) && (uVar18 != 0)) {
          if (*(int *)(lVar2 + 0x18) == 0) {
            uVar7 = FUN_1801659e0(*(undefined4 *)(lVar2 + 0x20),param_1[2] - (ulonglong)uVar18,
                                  uVar18);
          }
          else {
            uVar7 = FUN_180161270();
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
        if (((local_5c != 0) || (uVar18 != 0)) && (param_2 != 4)) {
          return local_res18;
        }
        if (local_res18 != 0) {
          return local_res18;
        }
        return -5;
      }
      *(undefined4 *)(lVar2 + 8) = 0x3f52;
LAB_1801653bc:
      return -4;
    case 6:
      goto switchD_180163f1b_caseD_6;
    case 7:
      goto switchD_180163f1b_caseD_7;
    case 8:
      goto switchD_180163f1b_caseD_8;
    case 9:
      for (; uVar17 < 0x20; uVar17 = uVar17 + 8) {
        uVar12 = 0;
        if (uVar18 == 0) goto LAB_18016541b;
        bVar9 = *_Src;
        uVar18 = uVar18 - 1;
        _Src = _Src + 1;
        uVar24 = uVar24 + ((uint)bVar9 << ((byte)uVar17 & 0x1f));
      }
      iVar5 = (uVar24 >> 8 & 0xff00) + ((uVar24 & 0xff00) + uVar24 * 0x10000) * 0x100 +
              (uVar24 >> 0x18);
      *(int *)(lVar2 + 0x20) = iVar5;
      *(int *)((longlong)param_1 + 0x4c) = iVar5;
      *(undefined4 *)(lVar2 + 8) = 0x3f3e;
      uVar24 = uVar11;
      uVar17 = uVar11;
    case 10:
      if (*(int *)(lVar2 + 0x14) == 0) {
        param_1[2] = (longlong)puVar21;
        *(uint *)(param_1 + 3) = uVar23;
        *param_1 = (longlong)_Src;
        *(uint *)(param_1 + 1) = uVar18;
        *(uint *)(lVar2 + 0x48) = uVar24;
        *(uint *)(lVar2 + 0x4c) = uVar17;
        return 2;
      }
      uVar7 = FUN_1801659e0(0,0,0);
      uVar19 = (ulonglong)local_res20;
      *(undefined4 *)(lVar2 + 0x20) = uVar7;
      *(undefined4 *)((longlong)param_1 + 0x4c) = uVar7;
      *(undefined4 *)(lVar2 + 8) = 0x3f3f;
      puVar21 = local_58;
switchD_180163f1b_caseD_b:
      uVar12 = uVar18;
      if (1 < param_2 - 5U) {
switchD_180163f1b_caseD_c:
        if (*(int *)(lVar2 + 0xc) == 0) {
          for (; uVar17 < 3; uVar17 = uVar17 + 8) {
            uVar12 = 0;
            if (uVar18 == 0) goto LAB_18016541b;
            bVar9 = *_Src;
            uVar18 = uVar18 - 1;
            _Src = _Src + 1;
            uVar24 = uVar24 + ((uint)bVar9 << ((byte)uVar17 & 0x1f));
          }
          *(uint *)(lVar2 + 0xc) = uVar24 & 1;
          uVar12 = uVar24 >> 1 & 3;
          if (uVar12 == 0) {
            *(undefined4 *)(lVar2 + 8) = 0x3f41;
          }
          else {
            if (uVar12 != 1) {
              if (uVar12 == 2) {
                *(undefined4 *)(lVar2 + 8) = 0x3f44;
                uVar17 = uVar17 - 3;
                uVar24 = uVar24 >> 3;
              }
              else {
                if (uVar12 != 3) goto LAB_180164712;
                uVar17 = uVar17 - 3;
                param_1[4] = (longlong)"invalid block type";
                *(undefined4 *)(lVar2 + 8) = 0x3f51;
                uVar24 = uVar24 >> 3;
              }
              break;
            }
            FUN_180163e10(lVar2);
            *(undefined4 *)(lVar2 + 8) = 0x3f47;
            if (param_2 == 6) {
              uVar24 = uVar24 >> 3;
              uVar17 = uVar17 - 3;
              uVar12 = uVar18;
              goto LAB_18016541b;
            }
          }
LAB_180164712:
          uVar17 = uVar17 - 3;
          uVar24 = uVar24 >> 3;
        }
        else {
          *(undefined4 *)(lVar2 + 8) = 0x3f4e;
          uVar12 = uVar17 & 7;
          uVar17 = uVar17 - uVar12;
          uVar24 = uVar24 >> (sbyte)uVar12;
        }
        break;
      }
      goto LAB_18016541b;
    case 0xb:
      goto switchD_180163f1b_caseD_b;
    case 0xc:
      goto switchD_180163f1b_caseD_c;
    case 0xd:
      uVar24 = uVar24 >> (sbyte)(uVar17 & 7);
      for (uVar17 = uVar17 - (uVar17 & 7); uVar17 < 0x20; uVar17 = uVar17 + 8) {
        uVar12 = 0;
        if (uVar18 == 0) goto LAB_18016541b;
        bVar9 = *_Src;
        uVar18 = uVar18 - 1;
        _Src = _Src + 1;
        uVar24 = uVar24 + ((uint)bVar9 << ((byte)uVar17 & 0x1f));
      }
      if ((uVar24 & 0xffff) == ~uVar24 >> 0x10) {
        *(uint *)(lVar2 + 0x50) = uVar24 & 0xffff;
        *(undefined4 *)(lVar2 + 8) = 0x3f42;
        uVar12 = uVar18;
        uVar24 = uVar11;
        uVar17 = uVar11;
        if (param_2 != 6) goto switchD_180163f1b_caseD_e;
        goto LAB_18016541b;
      }
      param_1[4] = (longlong)"invalid stored block lengths";
      *(undefined4 *)(lVar2 + 8) = 0x3f51;
      break;
    case 0xe:
switchD_180163f1b_caseD_e:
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
      _Size = (size_t)uVar12;
      if (uVar23 < uVar12) {
        _Size = uVar19 & 0xffffffff;
      }
      iVar5 = (int)_Size;
      uVar12 = uVar18;
      if (iVar5 != 0) {
        memcpy(puVar21,_Src,_Size);
        local_res20 = local_res20 - iVar5;
        uVar19 = (ulonglong)local_res20;
        _Src = _Src + _Size;
        local_58 = local_58 + _Size;
        uVar18 = uVar18 - iVar5;
        *(int *)(lVar2 + 0x50) = *(int *)(lVar2 + 0x50) - iVar5;
        puVar21 = local_58;
        break;
      }
      goto LAB_18016541b;
    case 0x10:
      for (; uVar17 < 0xe; uVar17 = uVar17 + 8) {
        uVar12 = 0;
        if (uVar18 == 0) goto LAB_18016541b;
        bVar9 = *_Src;
        uVar18 = uVar18 - 1;
        _Src = _Src + 1;
        uVar24 = uVar24 + ((uint)bVar9 << ((byte)uVar17 & 0x1f));
      }
      uVar17 = uVar17 - 0xe;
      uVar23 = uVar24 >> 10;
      uVar12 = (uVar24 & 0x1f) + 0x101;
      uVar11 = (uVar24 >> 5 & 0x1f) + 1;
      uVar24 = uVar24 >> 0xe;
      *(uint *)(lVar2 + 0x7c) = uVar12;
      *(uint *)(lVar2 + 0x80) = uVar11;
      *(uint *)(lVar2 + 0x78) = (uVar23 & 0xf) + 4;
      if ((uVar12 < 0x11f) && (uVar11 < 0x1f)) {
        *(undefined4 *)(lVar2 + 0x84) = 0;
        *(undefined4 *)(lVar2 + 8) = 0x3f45;
        goto switchD_180163f1b_caseD_11;
      }
      param_1[4] = (longlong)"too many length or distance symbols";
      *(undefined4 *)(lVar2 + 8) = 0x3f51;
      break;
    case 0x11:
switchD_180163f1b_caseD_11:
      if (*(uint *)(lVar2 + 0x84) < *(uint *)(lVar2 + 0x78)) {
        do {
          for (; uVar17 < 3; uVar17 = uVar17 + 8) {
            uVar12 = 0;
            if (uVar18 == 0) goto LAB_18016541b;
            bVar9 = *_Src;
            uVar18 = uVar18 - 1;
            _Src = _Src + 1;
            uVar24 = uVar24 + ((uint)bVar9 << ((byte)uVar17 & 0x1f));
          }
          uVar17 = uVar17 - 3;
          uVar10 = (ushort)uVar24;
          uVar24 = uVar24 >> 3;
          *(ushort *)
           (lVar2 + 0x90 +
           (ulonglong)*(ushort *)(&DAT_1802075b0 + (ulonglong)*(uint *)(lVar2 + 0x84) * 2) * 2) =
               uVar10 & 7;
          *(int *)(lVar2 + 0x84) = *(int *)(lVar2 + 0x84) + 1;
        } while (*(uint *)(lVar2 + 0x84) < *(uint *)(lVar2 + 0x78));
      }
      uVar12 = *(uint *)(lVar2 + 0x84);
      while (uVar12 < 0x13) {
        *(undefined2 *)
         (lVar2 + 0x90 +
         (ulonglong)*(ushort *)(&DAT_1802075b0 + (ulonglong)*(uint *)(lVar2 + 0x84) * 2) * 2) = 0;
        *(int *)(lVar2 + 0x84) = *(int *)(lVar2 + 0x84) + 1;
        uVar12 = *(uint *)(lVar2 + 0x84);
      }
      *(longlong *)(lVar2 + 0x88) = lVar2 + 0x550;
      *(longlong *)(lVar2 + 0x60) = lVar2 + 0x550;
      *(undefined4 *)(lVar2 + 0x70) = 7;
      local_res18 = FUN_1801677c0(0,lVar2 + 0x90,0x13,(longlong *)(lVar2 + 0x88),
                                  (undefined4 *)(lVar2 + 0x70),lVar2 + 0x310);
      uVar19 = (ulonglong)local_res20;
      if (local_res18 == 0) {
        *(undefined4 *)(lVar2 + 0x84) = 0;
        *(undefined4 *)(lVar2 + 8) = 0x3f46;
        goto switchD_180163f1b_caseD_12;
      }
      param_1[4] = (longlong)"invalid code lengths set";
      *(undefined4 *)(lVar2 + 8) = 0x3f51;
      puVar21 = local_58;
      break;
    case 0x12:
switchD_180163f1b_caseD_12:
      uVar11 = *(uint *)(lVar2 + 0x84);
      puVar21 = local_58;
      if (uVar11 < (uint)(*(int *)(lVar2 + 0x80) + *(int *)(lVar2 + 0x7c))) {
        do {
          local_60 = *(uint *)(*(longlong *)(lVar2 + 0x60) +
                              (ulonglong)
                              ((1 << ((byte)*(undefined4 *)(lVar2 + 0x70) & 0x1f)) - 1U & uVar24) *
                              4);
          uVar12 = uVar17;
          if (uVar17 < (local_60 >> 8 & 0xff)) {
            do {
              uVar12 = 0;
              if (uVar18 == 0) goto LAB_18016541b;
              uVar12 = uVar17 + 8;
              uVar18 = uVar18 - 1;
              uVar24 = uVar24 + ((uint)*_Src << ((byte)uVar17 & 0x1f));
              _Src = _Src + 1;
              local_60 = *(uint *)(*(longlong *)(lVar2 + 0x60) +
                                  (ulonglong)
                                  ((1 << ((byte)*(undefined4 *)(lVar2 + 0x70) & 0x1f)) - 1U & uVar24
                                  ) * 4);
              uVar17 = uVar12;
            } while (uVar12 < (local_60 >> 8 & 0xff));
          }
          uVar10 = (ushort)(local_60 >> 0x10);
          bVar9 = (byte)(local_60 >> 8);
          if (0xf < uVar10) {
            uVar17 = uVar12;
            if (uVar10 == 0x10) {
              for (; uVar17 < (local_60 >> 8 & 0xff) + 2; uVar17 = uVar17 + 8) {
                uVar12 = 0;
                if (uVar18 == 0) goto LAB_18016541b;
                bVar1 = *_Src;
                uVar18 = uVar18 - 1;
                _Src = _Src + 1;
                uVar24 = uVar24 + ((uint)bVar1 << ((byte)uVar17 & 0x1f));
              }
              uVar24 = uVar24 >> (bVar9 & 0x1f);
              uVar17 = uVar17 - bVar9;
              if (uVar11 != 0) {
                iVar5 = (uVar24 & 3) + 3;
                uVar17 = uVar17 - 2;
                uVar24 = uVar24 >> 2;
                uVar20 = *(undefined2 *)(lVar2 + 0x90 + (ulonglong)(uVar11 - 1) * 2);
                goto LAB_180164b8f;
              }
            }
            else {
              if (uVar10 == 0x11) {
                for (; uVar17 < bVar9 + 3; uVar17 = uVar17 + 8) {
                  uVar12 = 0;
                  if (uVar18 == 0) goto LAB_18016541b;
                  bVar1 = *_Src;
                  uVar18 = uVar18 - 1;
                  _Src = _Src + 1;
                  uVar24 = uVar24 + ((uint)bVar1 << ((byte)uVar17 & 0x1f));
                }
                iVar6 = -3;
                uVar24 = uVar24 >> (bVar9 & 0x1f);
                iVar5 = (uVar24 & 7) + 3;
                uVar24 = uVar24 >> 3;
              }
              else {
                for (; uVar17 < bVar9 + 7; uVar17 = uVar17 + 8) {
                  uVar12 = 0;
                  if (uVar18 == 0) goto LAB_18016541b;
                  bVar1 = *_Src;
                  uVar18 = uVar18 - 1;
                  _Src = _Src + 1;
                  uVar24 = uVar24 + ((uint)bVar1 << ((byte)uVar17 & 0x1f));
                }
                iVar6 = -7;
                uVar24 = uVar24 >> (bVar9 & 0x1f);
                iVar5 = (uVar24 & 0x7f) + 0xb;
                uVar24 = uVar24 >> 7;
              }
              uVar17 = uVar17 + (iVar6 - (uint)bVar9);
              uVar20 = 0;
LAB_180164b8f:
              if (uVar11 + iVar5 <= (uint)(*(int *)(lVar2 + 0x80) + *(int *)(lVar2 + 0x7c))) {
                for (; iVar5 != 0; iVar5 = iVar5 + -1) {
                  *(undefined2 *)(lVar2 + 0x90 + (ulonglong)*(uint *)(lVar2 + 0x84) * 2) = uVar20;
                  *(int *)(lVar2 + 0x84) = *(int *)(lVar2 + 0x84) + 1;
                }
                goto LAB_180164bcf;
              }
            }
            param_1[4] = (longlong)"invalid bit length repeat";
            *(undefined4 *)(lVar2 + 8) = 0x3f51;
            goto LAB_180164590;
          }
          *(ushort *)(lVar2 + 0x90 + (ulonglong)uVar11 * 2) = uVar10;
          uVar24 = uVar24 >> (bVar9 & 0x1f);
          uVar17 = uVar12 - (local_60 >> 8 & 0xff);
          *(int *)(lVar2 + 0x84) = *(int *)(lVar2 + 0x84) + 1;
LAB_180164bcf:
          uVar11 = *(uint *)(lVar2 + 0x84);
        } while (uVar11 < (uint)(*(int *)(lVar2 + 0x80) + *(int *)(lVar2 + 0x7c)));
      }
      if (*(int *)(lVar2 + 8) != 0x3f51) {
        if (*(short *)(lVar2 + 0x290) != 0) {
          *(undefined4 *)(lVar2 + 0x70) = 9;
          *(longlong *)(lVar2 + 0x88) = lVar2 + 0x550;
          *(longlong *)(lVar2 + 0x60) = lVar2 + 0x550;
          local_res18 = FUN_1801677c0(1,lVar2 + 0x90,*(undefined4 *)(lVar2 + 0x7c),lVar2 + 0x88,
                                      (undefined4 *)(lVar2 + 0x70),lVar2 + 0x310);
          if (local_res18 == 0) {
            *(undefined8 *)(lVar2 + 0x68) = *(undefined8 *)(lVar2 + 0x88);
            *(undefined4 *)(lVar2 + 0x74) = 6;
            local_res18 = FUN_1801677c0(2,(ulonglong)*(uint *)(lVar2 + 0x7c) * 2 + 0x90 + lVar2,
                                        *(undefined4 *)(lVar2 + 0x80),lVar2 + 0x88,
                                        (undefined4 *)(lVar2 + 0x74),lVar2 + 0x310);
            if (local_res18 == 0) {
              *(undefined4 *)(lVar2 + 8) = 0x3f47;
              puVar21 = local_58;
              uVar12 = uVar18;
              uVar23 = local_res20;
              if (param_2 != 6) goto switchD_180163f1b_caseD_13;
              goto LAB_18016541b;
            }
            pcVar8 = "invalid distances set";
          }
          else {
            pcVar8 = "invalid literal/lengths set";
          }
          param_1[4] = (longlong)pcVar8;
          *(undefined4 *)(lVar2 + 8) = 0x3f51;
          goto LAB_180164588;
        }
        param_1[4] = (longlong)"invalid code -- missing end-of-block";
        *(undefined4 *)(lVar2 + 8) = 0x3f51;
      }
      break;
    case 0x13:
switchD_180163f1b_caseD_13:
      *(undefined4 *)(lVar2 + 8) = 0x3f48;
    case 0x14:
      if ((5 < uVar18) && (0x101 < uVar23)) {
        param_1[2] = (longlong)puVar21;
        *(uint *)(param_1 + 3) = uVar23;
        *param_1 = (longlong)_Src;
        *(uint *)(param_1 + 1) = uVar18;
        *(uint *)(lVar2 + 0x48) = uVar24;
        *(uint *)(lVar2 + 0x4c) = uVar17;
        FUN_180167c00(param_1,local_64);
        local_58 = (undefined1 *)param_1[2];
        local_res20 = *(uint *)(param_1 + 3);
        uVar19 = (ulonglong)local_res20;
        _Src = (byte *)*param_1;
        uVar18 = *(uint *)(param_1 + 1);
        uVar17 = *(uint *)(lVar2 + 0x4c);
        puVar21 = local_58;
        uVar24 = *(uint *)(lVar2 + 0x48);
        if (*(int *)(lVar2 + 8) == 0x3f3f) {
          *(undefined4 *)(lVar2 + 0x1be4) = 0xffffffff;
        }
        break;
      }
      *(undefined4 *)(lVar2 + 0x1be4) = 0;
      uVar11 = *(uint *)(*(longlong *)(lVar2 + 0x60) +
                        (ulonglong)
                        ((1 << ((byte)*(undefined4 *)(lVar2 + 0x70) & 0x1f)) - 1U & uVar24) * 4);
      if (uVar17 < (uVar11 >> 8 & 0xff)) {
        do {
          uVar12 = 0;
          if (uVar18 == 0) goto LAB_18016541b;
          uVar12 = uVar17 + 8;
          uVar18 = uVar18 - 1;
          uVar24 = uVar24 + ((uint)*_Src << ((byte)uVar17 & 0x1f));
          _Src = _Src + 1;
          uVar11 = *(uint *)(*(longlong *)(lVar2 + 0x60) +
                            (ulonglong)
                            ((1 << ((byte)*(undefined4 *)(lVar2 + 0x70) & 0x1f)) - 1U & uVar24) * 4)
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
                          ((((1 << (cVar4 + bVar9 & 0x1f)) - 1U & uVar24) >> (bVar9 & 0x1f)) +
                          (uVar11 >> 0x10)) * 4);
        local_60 = uVar11;
        if (uVar17 < (uVar12 >> 8 & 0xff) + (uVar11 >> 8 & 0xff)) {
          do {
            uVar12 = 0;
            if (uVar18 == 0) goto LAB_18016541b;
            uVar24 = uVar24 + ((uint)*_Src << ((byte)uVar17 & 0x1f));
            uVar17 = uVar17 + 8;
            uVar18 = uVar18 - 1;
            _Src = _Src + 1;
            uVar12 = *(uint *)(*(longlong *)(lVar2 + 0x60) +
                              (ulonglong)
                              ((((1 << (cVar4 + bVar9 & 0x1f)) - 1U & uVar24) >> (bVar9 & 0x1f)) +
                              (uVar11 >> 0x10)) * 4);
          } while (uVar17 < (uVar12 >> 8 & 0xff) + (uint)bVar9);
        }
        uVar24 = uVar24 >> (bVar9 & 0x1f);
        uVar17 = uVar17 - bVar9;
        *(uint *)(lVar2 + 0x1be4) = (uint)bVar9;
      }
      uVar11 = uVar12 >> 8 & 0xff;
      *(int *)(lVar2 + 0x1be4) = *(int *)(lVar2 + 0x1be4) + uVar11;
      uVar24 = uVar24 >> ((byte)(uVar12 >> 8) & 0x1f);
      uVar17 = uVar17 - uVar11;
      *(uint *)(lVar2 + 0x50) = uVar12 >> 0x10;
      if ((char)uVar12 != '\0') {
        if ((uVar12 & 0x20) != 0) {
          *(undefined4 *)(lVar2 + 0x1be4) = 0xffffffff;
          goto LAB_180164580;
        }
        if ((uVar12 & 0x40) != 0) {
          param_1[4] = (longlong)"invalid literal/length code";
          *(undefined4 *)(lVar2 + 8) = 0x3f51;
          goto LAB_180164588;
        }
        *(undefined4 *)(lVar2 + 8) = 0x3f49;
        *(uint *)(lVar2 + 0x58) = uVar12 & 0xf;
switchD_180163f1b_caseD_15:
        uVar11 = *(uint *)(lVar2 + 0x58);
        if (uVar11 != 0) {
          for (; uVar17 < uVar11; uVar17 = uVar17 + 8) {
            uVar12 = 0;
            if (uVar18 == 0) goto LAB_18016541b;
            bVar9 = *_Src;
            uVar18 = uVar18 - 1;
            _Src = _Src + 1;
            uVar24 = uVar24 + ((uint)bVar9 << ((byte)uVar17 & 0x1f));
          }
          uVar17 = uVar17 - uVar11;
          uVar12 = (1 << ((byte)uVar11 & 0x1f)) - 1U & uVar24;
          uVar24 = uVar24 >> ((byte)uVar11 & 0x1f);
          *(int *)(lVar2 + 0x50) = *(int *)(lVar2 + 0x50) + uVar12;
          *(int *)(lVar2 + 0x1be4) = *(int *)(lVar2 + 0x1be4) + uVar11;
        }
        *(undefined4 *)(lVar2 + 8) = 0x3f4a;
        *(undefined4 *)(lVar2 + 0x1be8) = *(undefined4 *)(lVar2 + 0x50);
switchD_180163f1b_caseD_16:
        uVar11 = *(uint *)(*(longlong *)(lVar2 + 0x68) +
                          (ulonglong)
                          ((1 << ((byte)*(undefined4 *)(lVar2 + 0x74) & 0x1f)) - 1U & uVar24) * 4);
        if (uVar17 < (uVar11 >> 8 & 0xff)) {
          do {
            uVar12 = 0;
            if (uVar18 == 0) goto LAB_18016541b;
            uVar12 = uVar17 + 8;
            uVar18 = uVar18 - 1;
            uVar24 = uVar24 + ((uint)*_Src << ((byte)uVar17 & 0x1f));
            _Src = _Src + 1;
            uVar11 = *(uint *)(*(longlong *)(lVar2 + 0x68) +
                              (ulonglong)
                              ((1 << ((byte)*(undefined4 *)(lVar2 + 0x74) & 0x1f)) - 1U & uVar24) *
                              4);
            uVar17 = uVar12;
          } while (uVar12 < (uVar11 >> 8 & 0xff));
        }
        uVar12 = uVar11;
        if ((uVar11 & 0xf0) == 0) {
          bVar9 = (byte)(uVar11 >> 8);
          uVar12 = *(uint *)(*(longlong *)(lVar2 + 0x68) +
                            (ulonglong)
                            ((((1 << ((char)uVar11 + bVar9 & 0x1f)) - 1U & uVar24) >> (bVar9 & 0x1f)
                             ) + (uVar11 >> 0x10)) * 4);
          local_60 = uVar11;
          if (uVar17 < (uVar12 >> 8 & 0xff) + (uVar11 >> 8 & 0xff)) {
            do {
              uVar12 = 0;
              if (uVar18 == 0) goto LAB_18016541b;
              uVar24 = uVar24 + ((uint)*_Src << ((byte)uVar17 & 0x1f));
              uVar17 = uVar17 + 8;
              uVar18 = uVar18 - 1;
              _Src = _Src + 1;
              uVar12 = *(uint *)(*(longlong *)(lVar2 + 0x68) +
                                (ulonglong)
                                ((((1 << ((char)uVar11 + bVar9 & 0x1f)) - 1U & uVar24) >>
                                 (bVar9 & 0x1f)) + (uVar11 >> 0x10)) * 4);
            } while (uVar17 < (uVar12 >> 8 & 0xff) + (uint)bVar9);
          }
          uVar24 = uVar24 >> (bVar9 & 0x1f);
          uVar17 = uVar17 - bVar9;
          *(int *)(lVar2 + 0x1be4) = *(int *)(lVar2 + 0x1be4) + (uint)bVar9;
        }
        uVar19 = (ulonglong)local_res20;
        uVar11 = uVar12 >> 8 & 0xff;
        *(int *)(lVar2 + 0x1be4) = *(int *)(lVar2 + 0x1be4) + uVar11;
        uVar24 = uVar24 >> ((byte)(uVar12 >> 8) & 0x1f);
        uVar17 = uVar17 - uVar11;
        puVar21 = local_58;
        if ((uVar12 & 0x40) != 0) {
          param_1[4] = (longlong)"invalid distance code";
          *(undefined4 *)(lVar2 + 8) = 0x3f51;
          break;
        }
        *(undefined4 *)(lVar2 + 8) = 0x3f4b;
        *(uint *)(lVar2 + 0x54) = uVar12 >> 0x10;
        *(uint *)(lVar2 + 0x58) = uVar12 & 0xf;
switchD_180163f1b_caseD_17:
        uVar11 = *(uint *)(lVar2 + 0x58);
        if (uVar11 != 0) {
          for (; uVar17 < uVar11; uVar17 = uVar17 + 8) {
            uVar12 = 0;
            if (uVar18 == 0) goto LAB_18016541b;
            bVar9 = *_Src;
            uVar18 = uVar18 - 1;
            _Src = _Src + 1;
            uVar24 = uVar24 + ((uint)bVar9 << ((byte)uVar17 & 0x1f));
          }
          uVar17 = uVar17 - uVar11;
          uVar12 = (1 << ((byte)uVar11 & 0x1f)) - 1U & uVar24;
          uVar24 = uVar24 >> ((byte)uVar11 & 0x1f);
          *(int *)(lVar2 + 0x54) = *(int *)(lVar2 + 0x54) + uVar12;
          *(int *)(lVar2 + 0x1be4) = *(int *)(lVar2 + 0x1be4) + uVar11;
        }
        *(undefined4 *)(lVar2 + 8) = 0x3f4c;
switchD_180163f1b_caseD_18:
        uVar11 = (uint)uVar19;
        uVar12 = uVar18;
        if (uVar11 != 0) {
          uVar12 = *(uint *)(lVar2 + 0x54);
          if (local_64 - uVar11 < uVar12) {
            uVar12 = uVar12 - (local_64 - uVar11);
            if ((*(uint *)(lVar2 + 0x38) < uVar12) && (*(int *)(lVar2 + 0x1be0) != 0)) {
              param_1[4] = (longlong)"invalid distance too far back";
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
            if (uVar23 < uVar12) goto LAB_1801651f4;
          }
          else {
            lVar16 = (longlong)puVar21 - (ulonglong)uVar12;
            uVar23 = *(uint *)(lVar2 + 0x50);
LAB_1801651f4:
            uVar12 = uVar23;
            uVar23 = uVar12;
          }
          uVar14 = (ulonglong)uVar12;
          if (uVar11 < uVar12) {
            uVar14 = uVar19 & 0xffffffff;
          }
          local_res20 = uVar11 - (int)uVar14;
          uVar19 = (ulonglong)local_res20;
          *(uint *)(lVar2 + 0x50) = uVar23 - (int)uVar14;
          puVar22 = puVar21;
          do {
            local_58 = puVar22 + 1;
            *puVar22 = puVar22[lVar16 - (longlong)puVar21];
            uVar12 = (int)uVar14 - 1;
            uVar14 = (ulonglong)uVar12;
            puVar22 = local_58;
          } while (uVar12 != 0);
          puVar21 = local_58;
          if (*(int *)(lVar2 + 0x50) == 0) {
            *(undefined4 *)(lVar2 + 8) = 0x3f48;
          }
          break;
        }
        goto LAB_18016541b;
      }
      *(undefined4 *)(lVar2 + 8) = 0x3f4d;
      goto LAB_180164588;
    case 0x15:
      goto switchD_180163f1b_caseD_15;
    case 0x16:
      goto switchD_180163f1b_caseD_16;
    case 0x17:
      goto switchD_180163f1b_caseD_17;
    case 0x18:
      goto switchD_180163f1b_caseD_18;
    case 0x19:
      if (uVar23 == 0) goto LAB_18016541b;
      local_58 = puVar21 + 1;
      local_res20 = uVar23 - 1;
      uVar19 = (ulonglong)local_res20;
      *puVar21 = *(undefined1 *)(lVar2 + 0x50);
      *(undefined4 *)(lVar2 + 8) = 0x3f48;
      puVar21 = local_58;
      break;
    case 0x1a:
      uVar12 = uVar24;
      uVar15 = uVar17;
      if (*(int *)(lVar2 + 0x10) != 0) {
        for (; uVar17 < 0x20; uVar17 = uVar17 + 8) {
          uVar12 = 0;
          if (uVar18 == 0) goto LAB_18016541b;
          bVar9 = *_Src;
          uVar18 = uVar18 - 1;
          _Src = _Src + 1;
          uVar24 = uVar24 + ((uint)bVar9 << ((byte)uVar17 & 0x1f));
        }
        uVar23 = local_64 - uVar23;
        *(int *)((longlong)param_1 + 0x1c) = *(int *)((longlong)param_1 + 0x1c) + uVar23;
        *(int *)(lVar2 + 0x24) = *(int *)(lVar2 + 0x24) + uVar23;
        if (((*(byte *)(lVar2 + 0x10) & 4) != 0) && (uVar23 != 0)) {
          if (*(int *)(lVar2 + 0x18) == 0) {
            uVar7 = FUN_1801659e0(*(undefined4 *)(lVar2 + 0x20),
                                  (longlong)puVar21 - (ulonglong)uVar23,uVar23);
          }
          else {
            uVar7 = FUN_180161270();
          }
          uVar19 = (ulonglong)local_res20;
          *(undefined4 *)(lVar2 + 0x20) = uVar7;
          *(undefined4 *)((longlong)param_1 + 0x4c) = uVar7;
          puVar21 = local_58;
        }
        local_64 = (uint)uVar19;
        uVar12 = uVar11;
        uVar15 = uVar11;
        if ((*(byte *)(lVar2 + 0x10) & 4) != 0) {
          uVar23 = uVar24;
          if (*(int *)(lVar2 + 0x18) == 0) {
            uVar23 = ((uVar24 & 0xff00) + uVar24 * 0x10000) * 0x100 + (uVar24 >> 8 & 0xff00) +
                     (uVar24 >> 0x18);
          }
          if (uVar23 != *(uint *)(lVar2 + 0x20)) {
            param_1[4] = (longlong)"incorrect data check";
            *(undefined4 *)(lVar2 + 8) = 0x3f51;
            break;
          }
        }
      }
      uVar17 = uVar15;
      uVar24 = uVar12;
      *(undefined4 *)(lVar2 + 8) = 0x3f4f;
    case 0x1b:
      uVar12 = uVar24;
      uVar23 = uVar17;
      if ((*(int *)(lVar2 + 0x10) != 0) && (*(int *)(lVar2 + 0x18) != 0)) {
        for (; uVar17 < 0x20; uVar17 = uVar17 + 8) {
          uVar12 = 0;
          if (uVar18 == 0) goto LAB_18016541b;
          bVar9 = *_Src;
          uVar18 = uVar18 - 1;
          _Src = _Src + 1;
          uVar24 = uVar24 + ((uint)bVar9 << ((byte)uVar17 & 0x1f));
        }
        uVar12 = uVar11;
        uVar23 = uVar11;
        if (uVar24 != *(uint *)(lVar2 + 0x24)) {
          param_1[4] = (longlong)"incorrect length check";
          *(undefined4 *)(lVar2 + 8) = 0x3f51;
          break;
        }
      }
      uVar17 = uVar23;
      uVar24 = uVar12;
      *(undefined4 *)(lVar2 + 8) = 0x3f50;
switchD_180163f1b_caseD_1c:
      local_res18 = 1;
      uVar12 = uVar18;
      goto LAB_18016541b;
    case 0x1c:
      goto switchD_180163f1b_caseD_1c;
    case 0x1d:
      local_res18 = -3;
      goto LAB_18016541b;
    case 0x1e:
      goto LAB_1801653bc;
    }
LAB_180164590:
    iVar5 = *(int *)(lVar2 + 8);
  } while( true );
}

