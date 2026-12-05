
void FUN_180740040(longlong param_1,int param_2,int param_3,uint param_4)

{
  longlong lVar1;
  char cVar2;
  ushort uVar3;
  ushort uVar4;
  byte bVar5;
  int iVar6;
  ushort uVar7;
  uint uVar8;
  uint uVar9;
  longlong lVar10;
  int iVar11;
  byte *pbVar12;
  short sVar13;
  int iVar14;
  ulonglong uVar16;
  uint uVar17;
  ushort *puVar18;
  longlong lVar19;
  int iVar15;
  
  iVar6 = *(int *)(param_1 + 0x1714);
  uVar16 = (ulonglong)param_4;
  if (iVar6 < 0xc) {
    *(ushort *)(param_1 + 0x1710) =
         *(ushort *)(param_1 + 0x1710) | (short)param_2 + -0x101 << ((byte)iVar6 & 0x1f);
    *(int *)(param_1 + 0x1714) = iVar6 + 5;
  }
  else {
    uVar4 = (ushort)(param_2 + -0x101);
    *(ushort *)(param_1 + 0x1710) = *(ushort *)(param_1 + 0x1710) | uVar4 << ((byte)iVar6 & 0x1f);
    *(undefined1 *)((ulonglong)*(uint *)(param_1 + 0x28) + *(longlong *)(param_1 + 0x10)) =
         *(undefined1 *)(param_1 + 0x1710);
    *(int *)(param_1 + 0x28) = *(int *)(param_1 + 0x28) + 1;
    *(undefined1 *)((ulonglong)*(uint *)(param_1 + 0x28) + *(longlong *)(param_1 + 0x10)) =
         *(undefined1 *)(param_1 + 0x1711);
    *(int *)(param_1 + 0x28) = *(int *)(param_1 + 0x28) + 1;
    cVar2 = *(char *)(param_1 + 0x1714);
    *(int *)(param_1 + 0x1714) = *(int *)(param_1 + 0x1714) + -0xb;
    *(ushort *)(param_1 + 0x1710) = uVar4 >> (0x10U - cVar2 & 0x1f);
  }
  iVar6 = *(int *)(param_1 + 0x1714);
  if (iVar6 < 0xc) {
    *(ushort *)(param_1 + 0x1710) =
         *(ushort *)(param_1 + 0x1710) | (short)param_3 + -1 << ((byte)iVar6 & 0x1f);
    *(int *)(param_1 + 0x1714) = iVar6 + 5;
  }
  else {
    uVar4 = (short)param_3 - 1;
    *(ushort *)(param_1 + 0x1710) = *(ushort *)(param_1 + 0x1710) | uVar4 << ((byte)iVar6 & 0x1f);
    *(undefined1 *)((ulonglong)*(uint *)(param_1 + 0x28) + *(longlong *)(param_1 + 0x10)) =
         *(undefined1 *)(param_1 + 0x1710);
    *(int *)(param_1 + 0x28) = *(int *)(param_1 + 0x28) + 1;
    *(undefined1 *)((ulonglong)*(uint *)(param_1 + 0x28) + *(longlong *)(param_1 + 0x10)) =
         *(undefined1 *)(param_1 + 0x1711);
    *(int *)(param_1 + 0x28) = *(int *)(param_1 + 0x28) + 1;
    cVar2 = *(char *)(param_1 + 0x1714);
    *(int *)(param_1 + 0x1714) = *(int *)(param_1 + 0x1714) + -0xb;
    *(ushort *)(param_1 + 0x1710) = uVar4 >> (0x10U - cVar2 & 0x1f);
  }
  iVar6 = *(int *)(param_1 + 0x1714);
  if (iVar6 < 0xd) {
    *(ushort *)(param_1 + 0x1710) =
         *(ushort *)(param_1 + 0x1710) | (short)param_4 + -4 << ((byte)iVar6 & 0x1f);
    *(int *)(param_1 + 0x1714) = iVar6 + 4;
  }
  else {
    uVar4 = (short)param_4 - 4;
    *(ushort *)(param_1 + 0x1710) = *(ushort *)(param_1 + 0x1710) | uVar4 << ((byte)iVar6 & 0x1f);
    *(undefined1 *)((ulonglong)*(uint *)(param_1 + 0x28) + *(longlong *)(param_1 + 0x10)) =
         *(undefined1 *)(param_1 + 0x1710);
    *(int *)(param_1 + 0x28) = *(int *)(param_1 + 0x28) + 1;
    *(undefined1 *)((ulonglong)*(uint *)(param_1 + 0x28) + *(longlong *)(param_1 + 0x10)) =
         *(undefined1 *)(param_1 + 0x1711);
    *(int *)(param_1 + 0x28) = *(int *)(param_1 + 0x28) + 1;
    cVar2 = *(char *)(param_1 + 0x1714);
    *(int *)(param_1 + 0x1714) = *(int *)(param_1 + 0x1714) + -0xc;
    *(ushort *)(param_1 + 0x1710) = uVar4 >> (0x10U - cVar2 & 0x1f);
  }
  if (0 < (int)param_4) {
    pbVar12 = &UNK_180775f20;
    do {
      iVar6 = *(int *)(param_1 + 0x1714);
      if (iVar6 < 0xe) {
        sVar13 = *(short *)(param_1 + 0xaa6 + (ulonglong)*pbVar12 * 4);
        *(int *)(param_1 + 0x1714) = iVar6 + 3;
        *(ushort *)(param_1 + 0x1710) =
             *(ushort *)(param_1 + 0x1710) | sVar13 << ((byte)iVar6 & 0x1f);
      }
      else {
        uVar4 = *(ushort *)(param_1 + 0xaa6 + (ulonglong)*pbVar12 * 4);
        *(ushort *)(param_1 + 0x1710) =
             *(ushort *)(param_1 + 0x1710) | uVar4 << ((byte)iVar6 & 0x1f);
        *(undefined1 *)((ulonglong)*(uint *)(param_1 + 0x28) + *(longlong *)(param_1 + 0x10)) =
             *(undefined1 *)(param_1 + 0x1710);
        *(int *)(param_1 + 0x28) = *(int *)(param_1 + 0x28) + 1;
        *(undefined1 *)((ulonglong)*(uint *)(param_1 + 0x28) + *(longlong *)(param_1 + 0x10)) =
             *(undefined1 *)(param_1 + 0x1711);
        *(int *)(param_1 + 0x28) = *(int *)(param_1 + 0x28) + 1;
        cVar2 = *(char *)(param_1 + 0x1714);
        *(int *)(param_1 + 0x1714) = *(int *)(param_1 + 0x1714) + -0xd;
        *(ushort *)(param_1 + 0x1710) = uVar4 >> (0x10U - cVar2 & 0x1f);
      }
      pbVar12 = pbVar12 + 1;
      uVar16 = uVar16 - 1;
    } while (uVar16 != 0);
  }
  FUN_1807402c0(param_1,param_1 + 0xbc,param_2 + -1);
  uVar17 = 0xffffffff;
  iVar15 = 0;
  iVar6 = 7;
  iVar11 = 4;
  if (*(ushort *)(param_1 + 0x9b2) == 0) {
    iVar6 = 0x8a;
    iVar11 = 3;
  }
  if (-1 < param_3 + -1) {
    puVar18 = (ushort *)(param_1 + 0x9b6);
    lVar19 = (longlong)(param_3 + -1) + 1;
    uVar8 = (uint)*(ushort *)(param_1 + 0x9b2);
    do {
      iVar14 = iVar15 + 1;
      lVar10 = (longlong)(int)uVar8;
      uVar4 = *puVar18;
      uVar9 = (uint)uVar4;
      if ((iVar6 <= iVar14) || (uVar8 != uVar9)) {
        if (iVar14 < iVar11) {
          lVar1 = param_1 + lVar10 * 4;
          do {
            uVar7 = *(ushort *)(param_1 + lVar10 * 4 + 0xaa6);
            iVar6 = *(int *)(param_1 + 0x1714);
            if ((int)(0x10 - (uint)uVar7) < iVar6) {
              uVar3 = *(ushort *)(lVar1 + 0xaa4);
              *(ushort *)(param_1 + 0x1710) =
                   *(ushort *)(param_1 + 0x1710) | uVar3 << ((byte)iVar6 & 0x1f);
              *(undefined1 *)((ulonglong)*(uint *)(param_1 + 0x28) + *(longlong *)(param_1 + 0x10))
                   = *(undefined1 *)(param_1 + 0x1710);
              *(int *)(param_1 + 0x28) = *(int *)(param_1 + 0x28) + 1;
              *(undefined1 *)((ulonglong)*(uint *)(param_1 + 0x28) + *(longlong *)(param_1 + 0x10))
                   = *(undefined1 *)(param_1 + 0x1711);
              *(int *)(param_1 + 0x28) = *(int *)(param_1 + 0x28) + 1;
              cVar2 = *(char *)(param_1 + 0x1714);
              *(int *)(param_1 + 0x1714) = *(int *)(param_1 + 0x1714) + (uVar7 - 0x10);
              *(ushort *)(param_1 + 0x1710) = uVar3 >> (0x10U - cVar2 & 0x1f);
            }
            else {
              *(ushort *)(param_1 + 0x1710) =
                   *(ushort *)(param_1 + 0x1710) | *(short *)(lVar1 + 0xaa4) << ((byte)iVar6 & 0x1f)
              ;
              *(uint *)(param_1 + 0x1714) = iVar6 + (uint)uVar7;
            }
            iVar14 = iVar14 + -1;
          } while (iVar14 != 0);
        }
        else if (uVar8 == 0) {
          iVar6 = *(int *)(param_1 + 0x1714);
          sVar13 = (short)iVar14;
          bVar5 = (byte)iVar6;
          if (iVar14 < 0xb) {
            uVar7 = *(ushort *)(param_1 + 0xaea);
            if ((int)(0x10 - (uint)uVar7) < iVar6) {
              uVar3 = *(ushort *)(param_1 + 0xae8);
              *(ushort *)(param_1 + 0x1710) =
                   *(ushort *)(param_1 + 0x1710) | uVar3 << (bVar5 & 0x1f);
              *(undefined1 *)((ulonglong)*(uint *)(param_1 + 0x28) + *(longlong *)(param_1 + 0x10))
                   = *(undefined1 *)(param_1 + 0x1710);
              *(int *)(param_1 + 0x28) = *(int *)(param_1 + 0x28) + 1;
              *(undefined1 *)((ulonglong)*(uint *)(param_1 + 0x28) + *(longlong *)(param_1 + 0x10))
                   = *(undefined1 *)(param_1 + 0x1711);
              *(int *)(param_1 + 0x28) = *(int *)(param_1 + 0x28) + 1;
              cVar2 = *(char *)(param_1 + 0x1714);
              *(int *)(param_1 + 0x1714) = *(int *)(param_1 + 0x1714) + (uVar7 - 0x10);
              *(ushort *)(param_1 + 0x1710) = uVar3 >> (0x10U - cVar2 & 0x1f);
            }
            else {
              *(ushort *)(param_1 + 0x1710) =
                   *(ushort *)(param_1 + 0x1710) | *(short *)(param_1 + 0xae8) << (bVar5 & 0x1f);
              *(uint *)(param_1 + 0x1714) = iVar6 + (uint)uVar7;
            }
            iVar6 = *(int *)(param_1 + 0x1714);
            if (iVar6 < 0xe) {
              *(ushort *)(param_1 + 0x1710) =
                   *(ushort *)(param_1 + 0x1710) | sVar13 + -3 << ((byte)iVar6 & 0x1f);
              iVar6 = iVar6 + 3;
code_r0x0001807407e8:
              *(int *)(param_1 + 0x1714) = iVar6;
            }
            else {
              *(ushort *)(param_1 + 0x1710) =
                   *(ushort *)(param_1 + 0x1710) | sVar13 - 3U << ((byte)iVar6 & 0x1f);
              *(undefined1 *)((ulonglong)*(uint *)(param_1 + 0x28) + *(longlong *)(param_1 + 0x10))
                   = *(undefined1 *)(param_1 + 0x1710);
              *(int *)(param_1 + 0x28) = *(int *)(param_1 + 0x28) + 1;
              *(undefined1 *)((ulonglong)*(uint *)(param_1 + 0x28) + *(longlong *)(param_1 + 0x10))
                   = *(undefined1 *)(param_1 + 0x1711);
              *(int *)(param_1 + 0x28) = *(int *)(param_1 + 0x28) + 1;
              cVar2 = *(char *)(param_1 + 0x1714);
              *(int *)(param_1 + 0x1714) = *(int *)(param_1 + 0x1714) + -0xd;
              *(ushort *)(param_1 + 0x1710) = (ushort)(sVar13 - 3U) >> (0x10U - cVar2 & 0x1f);
            }
          }
          else {
            uVar7 = *(ushort *)(param_1 + 0xaee);
            if ((int)(0x10 - (uint)uVar7) < iVar6) {
              uVar3 = *(ushort *)(param_1 + 0xaec);
              *(ushort *)(param_1 + 0x1710) =
                   *(ushort *)(param_1 + 0x1710) | uVar3 << (bVar5 & 0x1f);
              *(undefined1 *)((ulonglong)*(uint *)(param_1 + 0x28) + *(longlong *)(param_1 + 0x10))
                   = *(undefined1 *)(param_1 + 0x1710);
              *(int *)(param_1 + 0x28) = *(int *)(param_1 + 0x28) + 1;
              *(undefined1 *)((ulonglong)*(uint *)(param_1 + 0x28) + *(longlong *)(param_1 + 0x10))
                   = *(undefined1 *)(param_1 + 0x1711);
              *(int *)(param_1 + 0x28) = *(int *)(param_1 + 0x28) + 1;
              cVar2 = *(char *)(param_1 + 0x1714);
              *(int *)(param_1 + 0x1714) = *(int *)(param_1 + 0x1714) + (uVar7 - 0x10);
              *(ushort *)(param_1 + 0x1710) = uVar3 >> (0x10U - cVar2 & 0x1f);
            }
            else {
              *(ushort *)(param_1 + 0x1710) =
                   *(ushort *)(param_1 + 0x1710) | *(short *)(param_1 + 0xaec) << (bVar5 & 0x1f);
              *(uint *)(param_1 + 0x1714) = iVar6 + (uint)uVar7;
            }
            iVar6 = *(int *)(param_1 + 0x1714);
            if (iVar6 < 10) {
              *(ushort *)(param_1 + 0x1710) =
                   *(ushort *)(param_1 + 0x1710) | sVar13 + -0xb << ((byte)iVar6 & 0x1f);
              iVar6 = iVar6 + 7;
              goto code_r0x0001807407e8;
            }
            *(ushort *)(param_1 + 0x1710) =
                 *(ushort *)(param_1 + 0x1710) | sVar13 - 0xbU << ((byte)iVar6 & 0x1f);
            *(undefined1 *)((ulonglong)*(uint *)(param_1 + 0x28) + *(longlong *)(param_1 + 0x10)) =
                 *(undefined1 *)(param_1 + 0x1710);
            *(int *)(param_1 + 0x28) = *(int *)(param_1 + 0x28) + 1;
            *(undefined1 *)((ulonglong)*(uint *)(param_1 + 0x28) + *(longlong *)(param_1 + 0x10)) =
                 *(undefined1 *)(param_1 + 0x1711);
            *(int *)(param_1 + 0x28) = *(int *)(param_1 + 0x28) + 1;
            cVar2 = *(char *)(param_1 + 0x1714);
            *(int *)(param_1 + 0x1714) = *(int *)(param_1 + 0x1714) + -9;
            *(ushort *)(param_1 + 0x1710) = (ushort)(sVar13 - 0xbU) >> (0x10U - cVar2 & 0x1f);
          }
        }
        else {
          if (uVar8 != uVar17) {
            uVar7 = *(ushort *)(param_1 + 0xaa6 + lVar10 * 4);
            iVar6 = *(int *)(param_1 + 0x1714);
            iVar14 = iVar15;
            if ((int)(0x10 - (uint)uVar7) < iVar6) {
              uVar3 = *(ushort *)(param_1 + 0xaa4 + lVar10 * 4);
              *(ushort *)(param_1 + 0x1710) =
                   *(ushort *)(param_1 + 0x1710) | uVar3 << ((byte)iVar6 & 0x1f);
              *(undefined1 *)((ulonglong)*(uint *)(param_1 + 0x28) + *(longlong *)(param_1 + 0x10))
                   = *(undefined1 *)(param_1 + 0x1710);
              *(int *)(param_1 + 0x28) = *(int *)(param_1 + 0x28) + 1;
              *(undefined1 *)((ulonglong)*(uint *)(param_1 + 0x28) + *(longlong *)(param_1 + 0x10))
                   = *(undefined1 *)(param_1 + 0x1711);
              *(int *)(param_1 + 0x28) = *(int *)(param_1 + 0x28) + 1;
              cVar2 = *(char *)(param_1 + 0x1714);
              *(int *)(param_1 + 0x1714) = *(int *)(param_1 + 0x1714) + (uVar7 - 0x10);
              *(ushort *)(param_1 + 0x1710) = uVar3 >> (0x10U - cVar2 & 0x1f);
            }
            else {
              *(ushort *)(param_1 + 0x1710) =
                   *(ushort *)(param_1 + 0x1710) |
                   *(short *)(param_1 + 0xaa4 + lVar10 * 4) << ((byte)iVar6 & 0x1f);
              *(uint *)(param_1 + 0x1714) = iVar6 + (uint)uVar7;
            }
          }
          uVar7 = *(ushort *)(param_1 + 0xae6);
          iVar6 = *(int *)(param_1 + 0x1714);
          if ((int)(0x10 - (uint)uVar7) < iVar6) {
            uVar3 = *(ushort *)(param_1 + 0xae4);
            *(ushort *)(param_1 + 0x1710) =
                 *(ushort *)(param_1 + 0x1710) | uVar3 << ((byte)iVar6 & 0x1f);
            *(undefined1 *)((ulonglong)*(uint *)(param_1 + 0x28) + *(longlong *)(param_1 + 0x10)) =
                 *(undefined1 *)(param_1 + 0x1710);
            *(int *)(param_1 + 0x28) = *(int *)(param_1 + 0x28) + 1;
            *(undefined1 *)((ulonglong)*(uint *)(param_1 + 0x28) + *(longlong *)(param_1 + 0x10)) =
                 *(undefined1 *)(param_1 + 0x1711);
            *(int *)(param_1 + 0x28) = *(int *)(param_1 + 0x28) + 1;
            cVar2 = *(char *)(param_1 + 0x1714);
            *(int *)(param_1 + 0x1714) = *(int *)(param_1 + 0x1714) + (uVar7 - 0x10);
            *(ushort *)(param_1 + 0x1710) = uVar3 >> (0x10U - cVar2 & 0x1f);
          }
          else {
            *(ushort *)(param_1 + 0x1710) =
                 *(ushort *)(param_1 + 0x1710) | *(short *)(param_1 + 0xae4) << ((byte)iVar6 & 0x1f)
            ;
            *(uint *)(param_1 + 0x1714) = iVar6 + (uint)uVar7;
          }
          iVar6 = *(int *)(param_1 + 0x1714);
          if (iVar6 < 0xf) {
            *(ushort *)(param_1 + 0x1710) =
                 *(ushort *)(param_1 + 0x1710) | (short)iVar14 + -3 << ((byte)iVar6 & 0x1f);
            iVar6 = iVar6 + 2;
            goto code_r0x0001807407e8;
          }
          uVar7 = (short)iVar14 - 3;
          *(ushort *)(param_1 + 0x1710) =
               *(ushort *)(param_1 + 0x1710) | uVar7 << ((byte)iVar6 & 0x1f);
          *(undefined1 *)((ulonglong)*(uint *)(param_1 + 0x28) + *(longlong *)(param_1 + 0x10)) =
               *(undefined1 *)(param_1 + 0x1710);
          *(int *)(param_1 + 0x28) = *(int *)(param_1 + 0x28) + 1;
          *(undefined1 *)((ulonglong)*(uint *)(param_1 + 0x28) + *(longlong *)(param_1 + 0x10)) =
               *(undefined1 *)(param_1 + 0x1711);
          *(int *)(param_1 + 0x28) = *(int *)(param_1 + 0x28) + 1;
          cVar2 = *(char *)(param_1 + 0x1714);
          *(int *)(param_1 + 0x1714) = *(int *)(param_1 + 0x1714) + -0xe;
          *(ushort *)(param_1 + 0x1710) = uVar7 >> (0x10U - cVar2 & 0x1f);
        }
        uVar17 = uVar8;
        iVar14 = 0;
        if (uVar4 == 0) {
          iVar6 = 0x8a;
          iVar11 = 3;
        }
        else if (uVar8 == uVar9) {
          iVar6 = 6;
          iVar11 = 3;
        }
        else {
          iVar6 = 7;
          iVar11 = 4;
          iVar14 = 0;
        }
      }
      iVar15 = iVar14;
      puVar18 = puVar18 + 2;
      lVar19 = lVar19 + -1;
      uVar8 = uVar9;
    } while (lVar19 != 0);
  }
  return;
}

