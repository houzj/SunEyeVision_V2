
/* WARNING: Removing unreachable block (ram,0x00018058d7d1) */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18058d1f0(undefined8 *param_1,short *param_2)

{
  code *pcVar1;
  bool bVar2;
  int iVar3;
  longlong lVar4;
  ulonglong uVar5;
  ushort *puVar6;
  ushort *puVar7;
  ulonglong uVar8;
  ushort *puVar9;
  ulonglong uVar10;
  uint uVar11;
  ushort *puVar12;
  ulonglong uVar13;
  uint uVar14;
  uint uVar15;
  undefined1 auStack_b8 [32];
  undefined4 uStack_98;
  undefined8 uStack_90;
  ushort uStack_88;
  undefined6 uStack_86;
  ulonglong uStack_78;
  ulonglong uStack_70;
  undefined8 auStack_68 [3];
  ulonglong uStack_50;
  ulonglong uStack_48;
  
  uStack_90 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_b8;
  uVar13 = 0;
  uVar14 = 0;
  uStack_98 = 0;
  uStack_70 = 7;
  uStack_78 = 0;
  uStack_88 = 0;
  FUN_180582c10(&uStack_88,&UNK_1807c92c0);
  if (param_2 == (short *)0x0) {
    printf(&UNK_1807ca8b8);
    param_1[3] = 7;
    param_1[2] = 0;
    *(undefined2 *)param_1 = 0;
    if (uStack_70 < 8) {
      if (uStack_78 + 1 != 0) {
        memmove(param_1,&uStack_88,(uStack_78 + 1) * 2);
      }
    }
    else {
      *param_1 = CONCAT62(uStack_86,uStack_88);
    }
    param_1[2] = uStack_78;
    param_1[3] = uStack_70;
    goto code_r0x00018058d980;
  }
  uVar5 = uVar13;
  if (*param_2 != 0) {
    uVar5 = 0xffffffffffffffff;
    do {
      uVar5 = uVar5 + 1;
    } while (param_2[uVar5] != 0);
  }
  FUN_180582c10(&uStack_88,param_2,uVar5);
  lVar4 = FUN_180582790(&uStack_88,&UNK_1807c92c4,0,2);
  uVar15 = 1;
  uVar10 = uVar13;
  uVar5 = uVar13;
  if (((lVar4 != 0) ||
      ((lVar4 = FUN_180582790(&uStack_88,&UNK_1807c92bc,2,1), uVar8 = uStack_78, lVar4 != -1 &&
       (uVar10 = lVar4 + 1, uVar10 != 0xffffffffffffffff)))) &&
     (uVar8 = uStack_78, uVar10 < uStack_78)) {
    do {
      puVar6 = &uStack_88;
      if (7 < uStack_70) {
        puVar6 = (ushort *)CONCAT62(uStack_86,uStack_88);
      }
      if (puVar6[uVar10] == 0x5c) {
        puVar6 = &uStack_88;
        if (7 < uStack_70) {
          puVar6 = (ushort *)CONCAT62(uStack_86,uStack_88);
        }
        puVar6[uVar10] = 0x2f;
        uVar8 = uStack_78;
      }
      uVar10 = uVar10 + 1;
    } while (uVar10 < uVar8);
  }
  while (uVar5 = FUN_180582790(&uStack_88,&UNK_1807c92cc,uVar5,2), uVar10 = uVar13,
        uVar5 != 0xffffffffffffffff) {
    if (uVar8 < uVar5) {
      __Xout_of_range_std__YAXPEBD_Z(&UNK_1807c5858);
      pcVar1 = (code *)swi(3);
      (*pcVar1)();
      return;
    }
    if (uVar8 - uVar5 < 2) {
      puVar6 = &uStack_88;
      if (7 < uStack_70) {
        puVar6 = (ushort *)CONCAT62(uStack_86,uStack_88);
      }
      uStack_78 = uVar5;
      puVar6[uVar5] = 0;
      uVar8 = uStack_78;
    }
    else {
      puVar6 = &uStack_88;
      if (7 < uStack_70) {
        puVar6 = (ushort *)CONCAT62(uStack_86,uStack_88);
      }
      uVar8 = uVar8 - 1;
      if (uVar8 - uVar5 != 0) {
        memmove(puVar6 + uVar5,puVar6 + uVar5 + 1,(uVar8 - uVar5) * 2);
      }
      puVar6 = &uStack_88;
      if (7 < uStack_70) {
        puVar6 = (ushort *)CONCAT62(uStack_86,uStack_88);
      }
      uStack_78 = uVar8;
      puVar6[uVar8] = 0;
      uVar8 = uStack_78;
    }
  }
  while (uVar10 = FUN_180582790(&uStack_88,&UNK_1807c92d8,uVar10,3), uVar10 != 0xffffffffffffffff) {
    if (uVar8 < uVar10) {
      __Xout_of_range_std__YAXPEBD_Z(&UNK_1807c5858);
      pcVar1 = (code *)swi(3);
      (*pcVar1)();
      return;
    }
    if (uVar8 - uVar10 < 3) {
      puVar6 = &uStack_88;
      if (7 < uStack_70) {
        puVar6 = (ushort *)CONCAT62(uStack_86,uStack_88);
      }
      uStack_78 = uVar10;
      puVar6[uVar10] = 0;
      uVar8 = uStack_78;
    }
    else {
      puVar6 = &uStack_88;
      if (7 < uStack_70) {
        puVar6 = (ushort *)CONCAT62(uStack_86,uStack_88);
      }
      uVar8 = uVar8 - 2;
      if (uVar8 - uVar10 != 0) {
        memmove(puVar6 + uVar10,puVar6 + uVar10 + 2,(uVar8 - uVar10) * 2);
      }
      puVar6 = &uStack_88;
      if (7 < uStack_70) {
        puVar6 = (ushort *)CONCAT62(uStack_86,uStack_88);
      }
      uStack_78 = uVar8;
      puVar6[uVar8] = 0;
      uVar8 = uStack_78;
    }
  }
  puVar6 = (ushort *)FUN_1805818d0(&uStack_88,auStack_68,0,2);
  uVar5 = *(ulonglong *)(puVar6 + 8);
  if (7 < *(ulonglong *)(puVar6 + 0xc)) {
    puVar6 = *(ushort **)puVar6;
  }
  uVar10 = 2;
  if (uVar5 < 2) {
    uVar10 = uVar5;
  }
  uVar8 = uVar13;
  if (uVar10 != 0) {
    puVar7 = (ushort *)&UNK_1807c92e0;
    do {
      if (*puVar6 != *puVar7) {
        uVar8 = 1;
        if (*puVar6 < *puVar7) {
          uVar8 = 0xffffffff;
        }
        break;
      }
      puVar6 = puVar6 + 1;
      puVar7 = puVar7 + 1;
      uVar10 = uVar10 - 1;
    } while (uVar10 != 0);
  }
  uVar11 = (uint)uVar8;
  if (uVar11 == 0) {
    if (uVar5 < 2) {
      uVar11 = 0xffffffff;
    }
    else {
      uVar11 = (uint)(uVar5 != 2);
    }
  }
  if (7 < uStack_50) {
    __3_YAXPEAX_Z(auStack_68[0]);
  }
  if (uVar11 == 0) {
    if (uStack_78 < 3) {
      uStack_78 = 0;
      puVar6 = &uStack_88;
      if (7 < uStack_70) {
        puVar6 = (ushort *)CONCAT62(uStack_86,uStack_88);
      }
      *puVar6 = 0;
    }
    else {
      puVar6 = (ushort *)CONCAT62(uStack_86,uStack_88);
      puVar7 = &uStack_88;
      if (7 < uStack_70) {
        puVar7 = puVar6;
      }
      uVar5 = uStack_78 - 2;
      if (uVar5 != 0) {
        memmove(puVar7,puVar7 + 2,uVar5 * 2);
        puVar6 = (ushort *)CONCAT62(uStack_86,uStack_88);
      }
      uStack_78 = uVar5;
      puVar7 = &uStack_88;
      if (7 < uStack_70) {
        puVar7 = puVar6;
      }
      puVar7[uVar5] = 0;
    }
  }
  puVar6 = (ushort *)CONCAT62(uStack_86,uStack_88);
  puVar7 = &uStack_88;
  if (7 < uStack_70) {
    puVar7 = puVar6;
  }
  uVar5 = 2;
  if (uStack_78 < 2) {
    uVar5 = uStack_78;
  }
  puVar9 = (ushort *)&UNK_1807c92e8;
  if (uVar5 != 0) {
    puVar12 = (ushort *)&UNK_1807c92e8;
    do {
      if (*puVar7 != *puVar12) {
        uVar14 = uVar15;
        if (*puVar7 < *puVar12) {
          uVar14 = 0xffffffff;
        }
        break;
      }
      puVar7 = puVar7 + 1;
      puVar12 = puVar12 + 1;
      uVar5 = uVar5 - 1;
    } while (uVar5 != 0);
  }
  if (uVar14 == 0) {
    if (uStack_78 < 2) {
      uVar14 = 0xffffffff;
    }
    else {
      uVar14 = (uint)(uStack_78 != 2);
    }
  }
  if (uVar14 == 0) {
code_r0x00018058d95c:
    FUN_1805818d0(&uStack_88,param_1,0,uStack_78 - 1);
    if (7 < uStack_70) {
      __3_YAXPEAX_Z(CONCAT62(uStack_86,uStack_88));
    }
    goto code_r0x00018058d980;
  }
  if (uStack_78 == 4) {
    puVar7 = &uStack_88;
    if (7 < uStack_70) {
      puVar7 = puVar6;
    }
    iVar3 = isalpha(*puVar7);
    puVar6 = (ushort *)CONCAT62(uStack_86,uStack_88);
    if (iVar3 != 0) {
      puVar7 = &uStack_88;
      if (7 < uStack_70) {
        puVar7 = puVar6;
      }
      if (puVar7[1] == 0x3a) {
        puVar7 = &uStack_88;
        if (7 < uStack_70) {
          puVar7 = puVar6;
        }
        if (puVar7[2] == 0x2f) {
          puVar7 = &uStack_88;
          if (7 < uStack_70) {
            puVar7 = puVar6;
          }
          if (puVar7[3] == 0x2e) goto code_r0x00018058d95c;
        }
      }
    }
  }
  uVar14 = 0;
  if (uStack_78 < 2) {
code_r0x00018058d770:
    bVar2 = false;
  }
  else {
    puVar6 = (ushort *)FUN_1805818d0(&uStack_88,auStack_68,uStack_78 - 2,2);
    uVar13 = 2;
    uVar5 = *(ulonglong *)(puVar6 + 8);
    if (7 < *(ulonglong *)(puVar6 + 0xc)) {
      puVar6 = *(ushort **)puVar6;
    }
    uVar10 = 2;
    if (uVar5 < 2) {
      uVar10 = uVar5;
    }
    for (; uVar11 = uVar14, uVar10 != 0; uVar10 = uVar10 - 1) {
      if (*puVar6 != *puVar9) {
        uVar11 = uVar15;
        if (*puVar6 < *puVar9) {
          uVar11 = 0xffffffff;
        }
        break;
      }
      puVar6 = puVar6 + 1;
      puVar9 = puVar9 + 1;
    }
    if (uVar11 == 0) {
      if (uVar5 < 2) {
        uVar11 = 0xffffffff;
      }
      else {
        uVar11 = (uint)(uVar5 != 2);
      }
    }
    puVar6 = (ushort *)CONCAT62(uStack_86,uStack_88);
    if (uVar11 != 0) goto code_r0x00018058d770;
    bVar2 = true;
    uVar13 = 2;
  }
  if ((uVar13 != 0) && (7 < uStack_50)) {
    __3_YAXPEAX_Z(auStack_68[0]);
    puVar6 = (ushort *)CONCAT62(uStack_86,uStack_88);
  }
  if (bVar2) {
    uVar13 = uStack_78 - 2;
    if (uStack_78 < uVar13) {
      __Xout_of_range_std__YAXPEBD_Z(&UNK_1807c5858);
      pcVar1 = (code *)swi(3);
      (*pcVar1)();
      return;
    }
    uStack_78 = uVar13;
    puVar7 = &uStack_88;
    if (7 < uStack_70) {
      puVar7 = puVar6;
    }
    puVar7[uVar13] = 0;
    puVar6 = (ushort *)CONCAT62(uStack_86,uStack_88);
  }
  puVar7 = &uStack_88;
  if (7 < uStack_70) {
    puVar7 = puVar6;
  }
  uVar13 = (ulonglong)(uStack_78 != 0);
  if (uVar13 != 0) {
    puVar9 = (ushort *)&UNK_1807c92f0;
    do {
      if (*puVar7 != *puVar9) {
        uVar14 = uVar15;
        if (*puVar7 < *puVar9) {
          uVar14 = 0xffffffff;
        }
        break;
      }
      puVar7 = puVar7 + 1;
      puVar9 = puVar9 + 1;
      uVar13 = uVar13 - 1;
    } while (uVar13 != 0);
  }
  if (uVar14 == 0) {
    if (uStack_78 == 0) {
      uVar14 = 0xffffffff;
    }
    else {
      uVar14 = (uint)(uStack_78 != 1);
    }
  }
  if (uVar14 != 0) {
    if (uStack_78 == 3) {
      puVar7 = &uStack_88;
      if (7 < uStack_70) {
        puVar7 = puVar6;
      }
      iVar3 = isalpha(*puVar7);
      puVar6 = (ushort *)CONCAT62(uStack_86,uStack_88);
      if (iVar3 != 0) {
        puVar7 = &uStack_88;
        if (7 < uStack_70) {
          puVar7 = puVar6;
        }
        if (puVar7[1] == 0x3a) {
          puVar7 = &uStack_88;
          if (7 < uStack_70) {
            puVar7 = puVar6;
          }
          if (puVar7[2] == 0x2f) goto code_r0x00018058d90e;
        }
      }
    }
    if (uStack_78 != 0) {
      puVar7 = &uStack_88;
      if (7 < uStack_70) {
        puVar7 = puVar6;
      }
      if (puVar7[uStack_78 - 1] == 0x2f) {
        uVar13 = uStack_78 - 1;
        if (uStack_78 < uVar13) {
          __Xout_of_range_std__YAXPEBD_Z(&UNK_1807c5858);
          pcVar1 = (code *)swi(3);
          (*pcVar1)();
          return;
        }
        puVar7 = &uStack_88;
        if (7 < uStack_70) {
          puVar7 = puVar6;
        }
        uStack_78 = uVar13;
        puVar7[uVar13] = 0;
      }
    }
  }
code_r0x00018058d90e:
  param_1[3] = 7;
  param_1[2] = 0;
  *(undefined2 *)param_1 = 0;
  if (uStack_70 < 8) {
    if (uStack_78 + 1 != 0) {
      memmove(param_1,&uStack_88,(uStack_78 + 1) * 2);
    }
  }
  else {
    *param_1 = CONCAT62(uStack_86,uStack_88);
  }
  param_1[2] = uStack_78;
  param_1[3] = uStack_70;
code_r0x00018058d980:
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_b8);
  return;
}

