
char FUN_18073bf20(longlong *param_1,int param_2)

{
  longlong *plVar1;
  short *psVar2;
  undefined4 uVar3;
  uint uVar4;
  byte bVar5;
  longlong lVar6;
  longlong lVar7;
  short sVar8;
  ushort uVar9;
  uint uVar10;
  bool bVar11;
  
  lVar7 = 0;
  do {
    uVar10 = *(uint *)((longlong)param_1 + 0x9c);
    if (uVar10 < 0x106) {
      FUN_18073db10(param_1);
      uVar10 = *(uint *)((longlong)param_1 + 0x9c);
      if ((uVar10 < 0x106) && (param_2 == 0)) {
        return '\0';
      }
      if (uVar10 == 0) {
        uVar10 = *(uint *)((longlong)param_1 + 0x94);
        uVar4 = 2;
        if (uVar10 < 2) {
          uVar4 = uVar10;
        }
        *(uint *)((longlong)param_1 + 0x170c) = uVar4;
        if (param_2 == 4) {
          uVar4 = *(uint *)((longlong)param_1 + 0x84);
          if (-1 < (int)uVar4) {
            lVar7 = (ulonglong)uVar4 + param_1[10];
          }
          FUN_18073eeb0(param_1,lVar7,uVar10 - uVar4,1);
          *(undefined4 *)((longlong)param_1 + 0x84) = *(undefined4 *)((longlong)param_1 + 0x94);
          FUN_18073dd20(*param_1);
          return (*(int *)(*param_1 + 0x18) != 0) + '\x02';
        }
        if (*(int *)((longlong)param_1 + 0x16f4) != 0) {
          uVar4 = *(uint *)((longlong)param_1 + 0x84);
          if (-1 < (int)uVar4) {
            lVar7 = (ulonglong)uVar4 + param_1[10];
          }
          FUN_18073eeb0(param_1,lVar7,uVar10 - uVar4,0);
          *(undefined4 *)((longlong)param_1 + 0x84) = *(undefined4 *)((longlong)param_1 + 0x94);
          FUN_18073dd20(*param_1);
          if (*(int *)(*param_1 + 0x18) == 0) {
            return '\0';
          }
        }
        return '\x01';
      }
    }
    if (2 < uVar10) {
      uVar10 = ((uint)*(byte *)((ulonglong)(*(uint *)((longlong)param_1 + 0x94) + 2) + param_1[10])
               ^ (int)param_1[0xe] << ((byte)(int)param_1[0x10] & 0x1f)) &
               *(uint *)((longlong)param_1 + 0x7c);
      *(uint *)(param_1 + 0xe) = uVar10;
      *(undefined2 *)
       (param_1[0xc] +
       (ulonglong)(*(uint *)((longlong)param_1 + 0x94) & *(uint *)((longlong)param_1 + 0x4c)) * 2) =
           *(undefined2 *)(param_1[0xd] + (ulonglong)uVar10 * 2);
      uVar9 = *(ushort *)
               (param_1[0xc] +
               (ulonglong)
               (*(uint *)((longlong)param_1 + 0x94) & *(uint *)((longlong)param_1 + 0x4c)) * 2);
      *(undefined2 *)(param_1[0xd] + (ulonglong)*(uint *)(param_1 + 0xe) * 2) =
           *(undefined2 *)((longlong)param_1 + 0x94);
      if ((uVar9 != 0) &&
         (*(int *)((longlong)param_1 + 0x94) - (uint)uVar9 <=
          *(int *)((longlong)param_1 + 0x44) - 0x106U)) {
        uVar3 = FUN_18073de50(param_1);
        *(undefined4 *)(param_1 + 0x11) = uVar3;
      }
    }
    if (*(uint *)(param_1 + 0x11) < 3) {
      bVar5 = *(byte *)((ulonglong)*(uint *)((longlong)param_1 + 0x94) + param_1[10]);
      *(undefined2 *)(param_1[0x2df] + (ulonglong)*(uint *)((longlong)param_1 + 0x16f4) * 2) = 0;
      *(byte *)((ulonglong)*(uint *)((longlong)param_1 + 0x16f4) + param_1[0x2dd]) = bVar5;
      *(int *)((longlong)param_1 + 0x16f4) = *(int *)((longlong)param_1 + 0x16f4) + 1;
      psVar2 = (short *)((longlong)param_1 + (ulonglong)bVar5 * 4 + 0xbc);
      *psVar2 = *psVar2 + 1;
      bVar11 = *(int *)((longlong)param_1 + 0x16f4) == (int)param_1[0x2de] + -1;
      *(int *)((longlong)param_1 + 0x9c) = *(int *)((longlong)param_1 + 0x9c) + -1;
code_r0x00018073c1ea:
      *(int *)((longlong)param_1 + 0x94) = *(int *)((longlong)param_1 + 0x94) + 1;
    }
    else {
      sVar8 = *(short *)((longlong)param_1 + 0x94) - (short)param_1[0x13];
      lVar6 = param_1[0x11];
      *(short *)(param_1[0x2df] + (ulonglong)*(uint *)((longlong)param_1 + 0x16f4) * 2) = sVar8;
      bVar5 = (char)lVar6 - 3;
      uVar9 = sVar8 - 1;
      *(byte *)((ulonglong)*(uint *)((longlong)param_1 + 0x16f4) + param_1[0x2dd]) = bVar5;
      *(int *)((longlong)param_1 + 0x16f4) = *(int *)((longlong)param_1 + 0x16f4) + 1;
      psVar2 = (short *)((longlong)param_1 + (ulonglong)(byte)(&UNK_180775ad0)[bVar5] * 4 + 0x4c0);
      *psVar2 = *psVar2 + 1;
      if (uVar9 < 0x100) {
        bVar5 = (&UNK_180775bd0)[uVar9];
      }
      else {
        bVar5 = (&UNK_180775cd0)[uVar9 >> 7];
      }
      psVar2 = (short *)((longlong)param_1 + (longlong)(int)(uint)bVar5 * 4 + 0x9b0);
      *psVar2 = *psVar2 + 1;
      bVar11 = *(int *)((longlong)param_1 + 0x16f4) == (int)param_1[0x2de] + -1;
      uVar10 = *(uint *)(param_1 + 0x11);
      *(int *)((longlong)param_1 + 0x9c) = *(int *)((longlong)param_1 + 0x9c) - uVar10;
      if ((uVar10 <= *(uint *)(param_1 + 0x15)) && (2 < *(uint *)((longlong)param_1 + 0x9c))) {
        *(uint *)(param_1 + 0x11) = uVar10 - 1;
        do {
          *(int *)((longlong)param_1 + 0x94) = *(int *)((longlong)param_1 + 0x94) + 1;
          uVar10 = ((uint)*(byte *)((ulonglong)(*(uint *)((longlong)param_1 + 0x94) + 2) +
                                   param_1[10]) ^
                   (int)param_1[0xe] << ((byte)(int)param_1[0x10] & 0x1f)) &
                   *(uint *)((longlong)param_1 + 0x7c);
          *(uint *)(param_1 + 0xe) = uVar10;
          *(undefined2 *)
           (param_1[0xc] +
           (ulonglong)(*(uint *)((longlong)param_1 + 0x94) & *(uint *)((longlong)param_1 + 0x4c)) *
           2) = *(undefined2 *)(param_1[0xd] + (ulonglong)uVar10 * 2);
          *(undefined2 *)(param_1[0xd] + (ulonglong)*(uint *)(param_1 + 0xe) * 2) =
               *(undefined2 *)((longlong)param_1 + 0x94);
          plVar1 = param_1 + 0x11;
          *(int *)plVar1 = (int)*plVar1 + -1;
        } while ((int)*plVar1 != 0);
        goto code_r0x00018073c1ea;
      }
      *(int *)((longlong)param_1 + 0x94) = *(int *)((longlong)param_1 + 0x94) + uVar10;
      *(undefined4 *)(param_1 + 0x11) = 0;
      uVar10 = (uint)*(byte *)((ulonglong)*(uint *)((longlong)param_1 + 0x94) + param_1[10]);
      *(uint *)(param_1 + 0xe) = uVar10;
      *(uint *)(param_1 + 0xe) =
           (uVar10 << ((byte)(int)param_1[0x10] & 0x1f) ^
           (uint)*(byte *)((ulonglong)(*(uint *)((longlong)param_1 + 0x94) + 1) + param_1[10])) &
           *(uint *)((longlong)param_1 + 0x7c);
    }
    if (bVar11) {
      uVar10 = *(uint *)((longlong)param_1 + 0x84);
      lVar6 = lVar7;
      if (-1 < (int)uVar10) {
        lVar6 = (ulonglong)uVar10 + param_1[10];
      }
      FUN_18073eeb0(param_1,lVar6,*(int *)((longlong)param_1 + 0x94) - uVar10,0);
      *(undefined4 *)((longlong)param_1 + 0x84) = *(undefined4 *)((longlong)param_1 + 0x94);
      FUN_18073dd20(*param_1);
      if (*(int *)(*param_1 + 0x18) == 0) {
        return '\0';
      }
    }
  } while( true );
}

