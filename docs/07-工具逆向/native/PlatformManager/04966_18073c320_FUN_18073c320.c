
char FUN_18073c320(longlong *param_1,int param_2)

{
  longlong *plVar1;
  short *psVar2;
  int iVar3;
  int iVar4;
  int iVar5;
  longlong lVar6;
  byte bVar7;
  ulonglong uVar8;
  ulonglong uVar9;
  short sVar10;
  ushort uVar11;
  uint uVar12;
  uint uVar13;
  
  uVar9 = 0;
code_r0x00018073c360:
  do {
    uVar12 = *(uint *)((longlong)param_1 + 0x9c);
    if (uVar12 < 0x106) {
      FUN_18073db10(param_1);
      uVar12 = *(uint *)((longlong)param_1 + 0x9c);
      if ((uVar12 < 0x106) && (param_2 == 0)) {
        return '\0';
      }
      if (uVar12 == 0) {
        if ((int)param_1[0x12] != 0) {
          bVar7 = *(byte *)((ulonglong)(*(int *)((longlong)param_1 + 0x94) - 1) + param_1[10]);
          *(undefined2 *)(param_1[0x2df] + (ulonglong)*(uint *)((longlong)param_1 + 0x16f4) * 2) = 0
          ;
          *(byte *)((ulonglong)*(uint *)((longlong)param_1 + 0x16f4) + param_1[0x2dd]) = bVar7;
          *(int *)((longlong)param_1 + 0x16f4) = *(int *)((longlong)param_1 + 0x16f4) + 1;
          psVar2 = (short *)((longlong)param_1 + (ulonglong)bVar7 * 4 + 0xbc);
          *psVar2 = *psVar2 + 1;
          *(undefined4 *)(param_1 + 0x12) = 0;
        }
        uVar12 = *(uint *)((longlong)param_1 + 0x94);
        uVar13 = 2;
        if (uVar12 < 2) {
          uVar13 = uVar12;
        }
        *(uint *)((longlong)param_1 + 0x170c) = uVar13;
        if (param_2 != 4) {
          if (*(int *)((longlong)param_1 + 0x16f4) != 0) {
            uVar13 = *(uint *)((longlong)param_1 + 0x84);
            if (-1 < (int)uVar13) {
              uVar9 = (ulonglong)uVar13 + param_1[10];
            }
            FUN_18073eeb0(param_1,uVar9,uVar12 - uVar13,0);
            *(undefined4 *)((longlong)param_1 + 0x84) = *(undefined4 *)((longlong)param_1 + 0x94);
            FUN_18073dd20(*param_1);
            if (*(int *)(*param_1 + 0x18) == 0) {
              return '\0';
            }
          }
          return '\x01';
        }
        uVar13 = *(uint *)((longlong)param_1 + 0x84);
        if (-1 < (int)uVar13) {
          uVar9 = (ulonglong)uVar13 + param_1[10];
        }
        FUN_18073eeb0(param_1,uVar9,uVar12 - uVar13,1);
        *(undefined4 *)((longlong)param_1 + 0x84) = *(undefined4 *)((longlong)param_1 + 0x94);
        FUN_18073dd20(*param_1);
        return (*(int *)(*param_1 + 0x18) != 0) + '\x02';
      }
    }
    uVar8 = uVar9;
    if (2 < uVar12) {
      uVar12 = ((uint)*(byte *)((ulonglong)(*(uint *)((longlong)param_1 + 0x94) + 2) + param_1[10])
               ^ (int)param_1[0xe] << ((byte)(int)param_1[0x10] & 0x1f)) &
               *(uint *)((longlong)param_1 + 0x7c);
      *(uint *)(param_1 + 0xe) = uVar12;
      *(undefined2 *)
       (param_1[0xc] +
       (ulonglong)(*(uint *)((longlong)param_1 + 0x94) & *(uint *)((longlong)param_1 + 0x4c)) * 2) =
           *(undefined2 *)(param_1[0xd] + (ulonglong)uVar12 * 2);
      uVar8 = (ulonglong)
              *(ushort *)
               (param_1[0xc] +
               (ulonglong)
               (*(uint *)((longlong)param_1 + 0x94) & *(uint *)((longlong)param_1 + 0x4c)) * 2);
      *(undefined2 *)(param_1[0xd] + (ulonglong)*(uint *)(param_1 + 0xe) * 2) =
           *(undefined2 *)((longlong)param_1 + 0x94);
    }
    uVar12 = *(uint *)(param_1 + 0x11);
    *(undefined4 *)(param_1 + 0x11) = 2;
    *(uint *)(param_1 + 0x14) = uVar12;
    *(int *)((longlong)param_1 + 0x8c) = (int)param_1[0x13];
    if ((((int)uVar8 != 0) && (uVar12 < *(uint *)(param_1 + 0x15))) &&
       ((uint)(*(int *)((longlong)param_1 + 0x94) - (int)uVar8) <=
        *(int *)((longlong)param_1 + 0x44) - 0x106U)) {
      uVar12 = FUN_18073de50(param_1,uVar8);
      *(uint *)(param_1 + 0x11) = uVar12;
      if ((uVar12 < 6) &&
         (((int)param_1[0x16] == 1 ||
          ((uVar12 == 3 &&
           (0x1000 < (uint)(*(int *)((longlong)param_1 + 0x94) - (int)param_1[0x13]))))))) {
        *(undefined4 *)(param_1 + 0x11) = 2;
      }
    }
    uVar12 = *(uint *)(param_1 + 0x14);
    if ((uVar12 < 3) || (uVar12 < *(uint *)(param_1 + 0x11))) {
      if ((int)param_1[0x12] == 0) {
        *(int *)((longlong)param_1 + 0x94) = *(int *)((longlong)param_1 + 0x94) + 1;
        *(int *)((longlong)param_1 + 0x9c) = *(int *)((longlong)param_1 + 0x9c) + -1;
        *(undefined4 *)(param_1 + 0x12) = 1;
        goto code_r0x00018073c360;
      }
      bVar7 = *(byte *)((ulonglong)(*(int *)((longlong)param_1 + 0x94) - 1) + param_1[10]);
      *(undefined2 *)(param_1[0x2df] + (ulonglong)*(uint *)((longlong)param_1 + 0x16f4) * 2) = 0;
      *(byte *)((ulonglong)*(uint *)((longlong)param_1 + 0x16f4) + param_1[0x2dd]) = bVar7;
      *(int *)((longlong)param_1 + 0x16f4) = *(int *)((longlong)param_1 + 0x16f4) + 1;
      psVar2 = (short *)((longlong)param_1 + (ulonglong)bVar7 * 4 + 0xbc);
      *psVar2 = *psVar2 + 1;
      if (*(int *)((longlong)param_1 + 0x16f4) == (int)param_1[0x2de] + -1) {
        uVar12 = *(uint *)((longlong)param_1 + 0x84);
        uVar8 = uVar9;
        if (-1 < (int)uVar12) {
          uVar8 = (ulonglong)uVar12 + param_1[10];
        }
        FUN_18073eeb0(param_1,uVar8,*(int *)((longlong)param_1 + 0x94) - uVar12,0);
        *(undefined4 *)((longlong)param_1 + 0x84) = *(undefined4 *)((longlong)param_1 + 0x94);
        FUN_18073dd20(*param_1);
      }
      *(int *)((longlong)param_1 + 0x94) = *(int *)((longlong)param_1 + 0x94) + 1;
      *(int *)((longlong)param_1 + 0x9c) = *(int *)((longlong)param_1 + 0x9c) + -1;
    }
    else {
      iVar3 = *(int *)((longlong)param_1 + 0x94);
      iVar4 = *(int *)((longlong)param_1 + 0x9c);
      sVar10 = *(short *)((longlong)param_1 + 0x94) - *(short *)((longlong)param_1 + 0x8c);
      bVar7 = (char)uVar12 - 3;
      *(short *)(param_1[0x2df] + (ulonglong)*(uint *)((longlong)param_1 + 0x16f4) * 2) =
           sVar10 + -1;
      *(byte *)((ulonglong)*(uint *)((longlong)param_1 + 0x16f4) + param_1[0x2dd]) = bVar7;
      *(int *)((longlong)param_1 + 0x16f4) = *(int *)((longlong)param_1 + 0x16f4) + 1;
      uVar11 = sVar10 - 2;
      psVar2 = (short *)((longlong)param_1 + (ulonglong)(byte)(&UNK_180775ad0)[bVar7] * 4 + 0x4c0);
      *psVar2 = *psVar2 + 1;
      if (uVar11 < 0x100) {
        bVar7 = (&UNK_180775bd0)[uVar11];
      }
      else {
        bVar7 = (&UNK_180775cd0)[uVar11 >> 7];
      }
      psVar2 = (short *)((longlong)param_1 + (longlong)(int)(uint)bVar7 * 4 + 0x9b0);
      *psVar2 = *psVar2 + 1;
      lVar6 = param_1[0x2de];
      iVar5 = *(int *)((longlong)param_1 + 0x16f4);
      *(int *)((longlong)param_1 + 0x9c) =
           *(int *)((longlong)param_1 + 0x9c) + (1 - (int)param_1[0x14]);
      *(int *)(param_1 + 0x14) = (int)param_1[0x14] + -2;
      do {
        *(int *)((longlong)param_1 + 0x94) = *(int *)((longlong)param_1 + 0x94) + 1;
        uVar12 = *(uint *)((longlong)param_1 + 0x94);
        if (uVar12 <= (uint)(iVar4 + iVar3 + -3)) {
          uVar13 = ((uint)*(byte *)((ulonglong)(uVar12 + 2) + param_1[10]) ^
                   (int)param_1[0xe] << ((byte)(int)param_1[0x10] & 0x1f)) &
                   *(uint *)((longlong)param_1 + 0x7c);
          *(uint *)(param_1 + 0xe) = uVar13;
          *(undefined2 *)
           (param_1[0xc] + (ulonglong)(*(uint *)((longlong)param_1 + 0x4c) & uVar12) * 2) =
               *(undefined2 *)(param_1[0xd] + (ulonglong)uVar13 * 2);
          *(undefined2 *)(param_1[0xd] + (ulonglong)*(uint *)(param_1 + 0xe) * 2) =
               *(undefined2 *)((longlong)param_1 + 0x94);
        }
        plVar1 = param_1 + 0x14;
        *(int *)plVar1 = (int)*plVar1 + -1;
      } while ((int)*plVar1 != 0);
      *(int *)((longlong)param_1 + 0x94) = *(int *)((longlong)param_1 + 0x94) + 1;
      *(undefined4 *)(param_1 + 0x12) = 0;
      *(undefined4 *)(param_1 + 0x11) = 2;
      if (iVar5 != (int)lVar6 + -1) goto code_r0x00018073c360;
      uVar12 = *(uint *)((longlong)param_1 + 0x84);
      uVar8 = uVar9;
      if (-1 < (int)uVar12) {
        uVar8 = (ulonglong)uVar12 + param_1[10];
      }
      FUN_18073eeb0(param_1,uVar8,*(int *)((longlong)param_1 + 0x94) - uVar12,0);
      *(undefined4 *)((longlong)param_1 + 0x84) = *(undefined4 *)((longlong)param_1 + 0x94);
      FUN_18073dd20(*param_1);
    }
    if (*(int *)(*param_1 + 0x18) == 0) {
      return '\0';
    }
  } while( true );
}

