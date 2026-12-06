
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180151ea8(longlong param_1,longlong param_2,longlong param_3)

{
  int *piVar1;
  short *psVar2;
  short sVar3;
  ushort uVar4;
  undefined4 uVar5;
  int iVar6;
  int iVar7;
  undefined4 uVar8;
  longlong lVar9;
  undefined8 *puVar10;
  char cVar11;
  ulonglong uVar12;
  ushort *puVar13;
  undefined8 uVar14;
  ulonglong uVar15;
  ulonglong uVar16;
  uint uVar17;
  ulonglong uVar19;
  undefined4 uVar20;
  undefined4 uVar21;
  undefined4 uVar22;
  undefined1 auStack_f8 [32];
  longlong lStack_d8;
  undefined4 uStack_d0;
  undefined8 uStack_c8;
  undefined8 uStack_c0;
  int iStack_b8;
  ushort uStack_b4;
  ushort uStack_b2;
  undefined8 uStack_a8;
  undefined8 uStack_a0;
  undefined8 uStack_98;
  undefined4 uStack_90;
  undefined4 uStack_8c;
  undefined8 uStack_88;
  undefined1 auStack_80 [8];
  undefined1 auStack_78 [16];
  undefined1 auStack_68 [24];
  ulonglong uStack_50;
  ulonglong uVar18;
  
  uStack_50 = _DAT_1808559e0 ^ (ulonglong)auStack_f8;
  *(uint *)(param_2 + 0x38) = *(uint *)(param_2 + 0x38) & 0xfffdffff;
  uVar17 = *(uint *)(param_2 + 0x38);
  uVar19 = 0;
  if (((uVar17 >> 8 & 1) == 0) || ((uVar17 >> 0x19 & 1) == 0)) goto code_r0x0001801523d7;
  if (*(int *)(param_3 + 0x20) < 0) {
    *(uint *)(param_2 + 0x38) = uVar17 & 0xfffffeff;
    uVar5 = func_0x000180152d20(*(undefined4 *)(param_3 + 0x20));
    FUN_180148494(param_1,uVar5);
    uStack_a8 = CONCAT44(_UNK_1807c4964,_UNK_1807c4960);
    uStack_a0 = CONCAT44(_UNK_1807c496c,_UNK_1807c4968);
    (**(code **)(param_2 + 0x50))(param_2,0xffffffffffffffff,&uStack_a8);
    goto code_r0x0001801523d7;
  }
  iVar6 = GetNumberOfConsoleInputEvents(*(undefined8 *)(param_2 + 0xd8),&iStack_b8);
  if (iVar6 != 0) {
    uVar16 = 1;
    uStack_a8 = CONCAT44(_UNK_1807c4964,_UNK_1807c4960);
    uStack_a0 = CONCAT44(_UNK_1807c496c,_UNK_1807c4968);
    uVar18 = uVar19;
    uVar5 = _UNK_1807c4960;
    uVar20 = _UNK_1807c4964;
    uVar21 = _UNK_1807c4968;
    uVar22 = _UNK_1807c496c;
code_r0x000180151fc9:
    do {
      do {
        while( true ) {
          uVar12 = 0;
          iVar6 = 0;
          iVar7 = (int)uVar18;
          if (((iStack_b8 == 0) && (*(char *)(param_2 + 0x109) == '\0')) ||
             ((*(uint *)(param_2 + 0x38) & 0x100) == 0)) {
            if (0 < iVar7) {
              uStack_98._0_4_ = uVar5;
              uStack_98._4_4_ = uVar20;
              uStack_90 = uVar21;
              uStack_8c = uVar22;
              (**(code **)(param_2 + 0x50))(param_2,(longlong)iVar7,&uStack_98);
            }
            goto code_r0x0001801523d7;
          }
          if (*(byte *)(param_2 + 0x109) == 0) break;
          if (*(byte *)(param_2 + 0x108) < *(byte *)(param_2 + 0x109)) {
            if (iVar7 == 0) {
              puVar10 = (undefined8 *)(**(code **)(param_2 + 0x48))(auStack_78,param_2,0x400);
              uVar16 = 1;
              uVar5 = *(undefined4 *)puVar10;
              uVar20 = *(undefined4 *)((longlong)puVar10 + 4);
              uStack_a8 = *puVar10;
              uVar21 = (undefined4)puVar10[1];
              uVar22 = *(undefined4 *)((longlong)puVar10 + 0xc);
              uStack_a0 = puVar10[1];
            }
            uVar17 = iVar7 + (int)uVar16;
            uVar18 = (ulonglong)uVar17;
            *(undefined1 *)(uVar19 + uStack_a0) =
                 *(undefined1 *)((ulonglong)*(byte *)(param_2 + 0x108) + 0x100 + param_2);
            *(char *)(param_2 + 0x108) = *(char *)(param_2 + 0x108) + (char)uVar16;
            uVar19 = uVar19 + uVar16;
            if (uVar17 == (uint)uStack_a8) {
              uStack_98._0_4_ = uVar5;
              uStack_98._4_4_ = uVar20;
              uStack_90 = uVar21;
              uStack_8c = uVar22;
              (**(code **)(param_2 + 0x50))(param_2,(longlong)(int)uVar17,&uStack_98);
              uStack_a8 = CONCAT44(_UNK_1807c4964,_UNK_1807c4960);
              uStack_a0 = CONCAT44(_UNK_1807c496c,_UNK_1807c4968);
              uVar19 = uVar12;
              uVar5 = _UNK_1807c4960;
              uVar20 = _UNK_1807c4964;
              uVar21 = _UNK_1807c4968;
              uVar22 = _UNK_1807c496c;
              goto code_r0x000180152067;
            }
          }
          else {
            psVar2 = (short *)(param_2 + 0x114);
            *psVar2 = *psVar2 + -1;
            if (*psVar2 == 0) {
              *(undefined1 *)(param_2 + 0x109) = 0;
            }
            else {
              *(undefined1 *)(param_2 + 0x108) = 0;
            }
          }
        }
        iVar7 = ReadConsoleInputW(*(undefined8 *)(param_2 + 0xd8),param_2 + 0x10c,
                                  uVar16 & 0xffffffff,auStack_80);
        if (iVar7 == 0) goto code_r0x00018015236b;
        iStack_b8 = iStack_b8 + -1;
        if (*(short *)(param_2 + 0x10c) == 4) {
          EnterCriticalSection(0x18085de00);
          if ((lRam0000000180854fa8 != -1) &&
             (iVar6 = GetConsoleScreenBufferInfo(lRam0000000180854fa8,auStack_68), iVar6 != 0)) {
            FUN_180150924(auStack_68);
          }
          LeaveCriticalSection(0x18085de00);
          uVar12 = uVar18;
          goto code_r0x000180152067;
        }
        uVar16 = 1;
      } while ((*(short *)(param_2 + 0x10c) != 1) ||
              ((*(int *)(param_2 + 0x110) == 0 &&
               ((((*(byte *)(param_2 + 0x11c) & 2) == 0 && (*(short *)(param_2 + 0x116) != 0x12)) ||
                (*(short *)(param_2 + 0x11a) == 0))))));
      uVar17 = *(uint *)(param_2 + 0x11c);
      uVar15 = (ulonglong)uVar17;
    } while ((((uVar17 & 2) != 0) && ((uVar17 >> 8 & 1) == 0)) &&
            ((((((sVar3 = *(short *)(param_2 + 0x116), sVar3 == 0x2d ||
                 ((((sVar3 == 0x23 || (sVar3 == 0x28)) || (sVar3 == 0x22)) ||
                  ((sVar3 == 0x25 || (sVar3 == 0xc)))))) || (sVar3 == 0x27)) ||
               ((sVar3 == 0x24 || (sVar3 == 0x26)))) ||
              (((sVar3 == 0x21 || (((sVar3 == 0x60 || (sVar3 == 0x61)) || (sVar3 == 0x62)))) ||
               ((((sVar3 == 99 || (sVar3 == 100)) || (sVar3 == 0x65)) ||
                ((sVar3 == 0x66 || (sVar3 == 0x67)))))))) || ((sVar3 == 0x68 || (sVar3 == 0x69))))))
    ;
    puVar13 = (ushort *)(param_2 + 0x11a);
    uVar4 = *puVar13;
    if (uVar4 == 0) {
      lVar9 = func_0x00018014ffb4(*(undefined2 *)(param_2 + 0x116),
                                  CONCAT31((uint3)(uVar17 >> 0xc),(char)(uVar17 >> 4)) & 0xffffff01,
                                  CONCAT71((int7)((ulonglong)puVar13 >> 8),(uVar17 & 0xc) != 0),
                                  &uStack_88);
      uVar14 = uStack_88;
      if (lVar9 == 0) goto code_r0x000180151fc9;
      if ((uVar15 & 3) != 0) {
        *(undefined1 *)(param_2 + 0x100) = 0x1b;
        uVar12 = uVar16;
      }
      func_0x000180746604(param_2 + 0x100 + uVar12,lVar9,uStack_88);
      cVar11 = (char)uVar14 + (char)uVar12;
    }
    else {
      if ((0xd7ff < uVar4) && (uVar4 < 0xdc00)) {
        *(ushort *)(param_2 + 0x10a) = uVar4;
        goto code_r0x000180151fc9;
      }
      if ((((uVar17 & 3) != 0) && ((uVar17 & 0xc) == 0)) && (*(int *)(param_2 + 0x110) != 0)) {
        *(undefined1 *)(param_2 + 0x100) = 0x1b;
        iVar6 = 1;
      }
      if ((uVar4 < 0xdc00) || (0xdfff < uVar4)) {
        uVar14 = 1;
      }
      else {
        uStack_b4 = *(ushort *)(param_2 + 0x10a);
        uVar14 = 2;
        puVar13 = &uStack_b4;
        uStack_b2 = uVar4;
      }
      uStack_c0 = 0;
      uStack_c8 = 0;
      lStack_d8 = (longlong)iVar6 + 0x100 + param_2;
      uStack_d0 = 8;
      iVar7 = WideCharToMultiByte(0xfde9,0,puVar13,uVar14);
      *(undefined2 *)(param_2 + 0x10a) = 0;
      if (iVar7 == 0) goto code_r0x00018015236b;
      cVar11 = (char)iVar6 + (char)iVar7;
    }
    *(char *)(param_2 + 0x109) = cVar11;
    *(undefined1 *)(param_2 + 0x108) = 0;
    uVar12 = uVar18;
code_r0x000180152067:
    uVar16 = 1;
    uVar18 = uVar12;
    goto code_r0x000180151fc9;
  }
  uVar5 = GetLastError();
  FUN_180148494(param_1,uVar5);
  *(uint *)(param_2 + 0x38) = *(uint *)(param_2 + 0x38) & 0xfffffeff;
  uVar17 = *(uint *)(param_2 + 0x38);
  piVar1 = (int *)(param_2 + 100);
  *piVar1 = *piVar1 + -1;
  if ((((*piVar1 == 0) && ((uVar17 & 1) == 0)) && ((uVar17 & 0x40) != 0)) &&
     (*(uint *)(param_2 + 0x38) = uVar17 & 0xffffffbf, (uVar17 & 0x20) != 0)) {
    piVar1 = (int *)(*(longlong *)(param_2 + 0x10) + 0x10);
    *piVar1 = *piVar1 + -1;
  }
  puVar10 = &uStack_a8;
  uStack_a8 = CONCAT44(_UNK_1807c4964,_UNK_1807c4960);
  uStack_a0 = CONCAT44(_UNK_1807c496c,_UNK_1807c4968);
  goto code_r0x000180151fa3;
code_r0x00018015236b:
  uVar8 = GetLastError();
  FUN_180148494(param_1,uVar8);
  *(uint *)(param_2 + 0x38) = *(uint *)(param_2 + 0x38) & 0xfffffeff;
  piVar1 = (int *)(param_2 + 100);
  *piVar1 = *piVar1 + -1;
  uVar17 = *(uint *)(param_2 + 0x38);
  if (((*piVar1 == 0) && ((uVar17 & 1) == 0)) &&
     (((uVar17 & 0x40) != 0 &&
      (*(uint *)(param_2 + 0x38) = uVar17 & 0xffffffbf, (uVar17 & 0x20) != 0)))) {
    piVar1 = (int *)(*(longlong *)(param_2 + 0x10) + 0x10);
    *piVar1 = *piVar1 + -1;
  }
  puVar10 = &uStack_98;
  uStack_98._0_4_ = uVar5;
  uStack_98._4_4_ = uVar20;
  uStack_90 = uVar21;
  uStack_8c = uVar22;
code_r0x000180151fa3:
  (**(code **)(param_2 + 0x50))(param_2,0xffffffffffffffff,puVar10);
code_r0x0001801523d7:
  if (((*(uint *)(param_2 + 0x38) & 0x100) != 0) && ((*(uint *)(param_2 + 0x38) & 0x20000) == 0)) {
    func_0x00018014ffa0(param_1,param_2);
  }
  uVar17 = *(uint *)(param_2 + 0x38);
  *(int *)(param_2 + 0x60) = *(int *)(param_2 + 0x60) + -1;
  if ((((uVar17 & 1) != 0) && (*(int *)(param_2 + 0x60) == 0)) && ((uVar17 & 4) == 0)) {
    *(uint *)(param_2 + 0x38) = uVar17 | 4;
    *(undefined8 *)(param_2 + 0x30) = *(undefined8 *)(param_1 + 0x58);
    *(longlong *)(param_1 + 0x58) = param_2;
  }
  FUN_180745b60(uStack_50 ^ (ulonglong)auStack_f8);
  return;
}

