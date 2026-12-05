
longlong FUN_180026200(longlong param_1,longlong param_2)

{
  size_t _Size;
  ulonglong uVar1;
  ulonglong uVar2;
  size_t sVar3;
  undefined1 uVar4;
  undefined1 uVar5;
  int iVar6;
  void *pvVar7;
  ulonglong uVar8;
  ulonglong uVar9;
  ulonglong uVar10;
  longlong lVar11;
  longlong lVar12;
  short sVar13;
  ulonglong uVar14;
  
  sVar13 = *(short *)(param_1 + 8);
  uVar8 = 0;
  uVar1 = uVar8;
  do {
    *(char *)(uVar1 + param_2) = (char)sVar13;
    uVar1 = uVar1 + 1;
    sVar13 = sVar13 >> 8;
  } while (uVar1 < 2);
  lVar11 = 2;
  if (*(longlong *)(param_1 + 0x38) == *(longlong *)(param_1 + 0x40)) {
    uVar9 = *(ulonglong *)(param_1 + 0x28);
    uVar1 = uVar8;
    if (0x2020 < uVar9) {
      lVar12 = lVar11;
      uVar14 = uVar8;
      do {
        iVar6 = 0x2020;
        uVar2 = uVar8;
        do {
          *(char *)((int)lVar12 + param_2 + uVar2) = (char)iVar6;
          uVar2 = uVar2 + 1;
          iVar6 = iVar6 >> 8;
        } while (uVar2 < 2);
        memmove((void *)(lVar12 + 2 + param_2),(void *)(*(longlong *)(param_1 + 0x10) + uVar14),
                0x2020);
        lVar11 = lVar12 + 0x2022;
        uVar9 = uVar9 - 0x2020;
        if (uVar9 != 0) {
          uVar1 = uVar1 + 1;
          uVar14 = uVar14 + 0x2020;
          uVar2 = uVar8;
          uVar4 = 0x3c;
          do {
            *(undefined1 *)((int)lVar11 + param_2 + uVar2) = uVar4;
            uVar2 = uVar2 + 1;
            uVar4 = 0;
          } while (uVar2 < 2);
          lVar11 = lVar12 + 0x2024;
        }
        lVar12 = lVar11;
      } while (0x2020 < uVar9);
    }
    uVar14 = uVar9;
    do {
      *(char *)((int)lVar11 + param_2 + uVar8) = (char)uVar14;
      uVar8 = uVar8 + 1;
      uVar14 = uVar14 >> 8;
    } while (uVar8 < 2);
    pvVar7 = (void *)(uVar1 * 0x2020 + *(longlong *)(param_1 + 0x10));
    uVar1 = uVar9;
  }
  else {
    _Size = **(size_t **)(param_1 + 0x38);
    uVar9 = *(longlong *)(param_1 + 0x40) - *(longlong *)(param_1 + 0x38) >> 3;
    uVar1 = uVar8;
    sVar3 = _Size;
    do {
      *(char *)(param_2 + 2 + uVar1) = (char)sVar3;
      uVar1 = uVar1 + 1;
      sVar3 = sVar3 >> 8;
    } while (uVar1 < 2);
    memmove((void *)(param_2 + 4),*(void **)(param_1 + 0x10),_Size);
    uVar1 = 1;
    lVar11 = _Size + 4;
    uVar4 = 0x3c;
    if (1 < uVar9) {
      do {
        uVar14 = uVar8;
        uVar5 = uVar4;
        do {
          *(undefined1 *)((int)lVar11 + param_2 + uVar14) = uVar5;
          uVar14 = uVar14 + 1;
          uVar5 = 0;
        } while (uVar14 < 2);
        uVar10 = *(longlong *)(*(longlong *)(param_1 + 0x38) + uVar1 * 8) -
                 *(longlong *)(*(longlong *)(param_1 + 0x38) + -8 + uVar1 * 8);
        uVar14 = uVar8;
        uVar2 = uVar10;
        do {
          *(char *)(((int)lVar11 + 2) + param_2 + uVar14) = (char)uVar2;
          uVar14 = uVar14 + 1;
          uVar2 = uVar2 >> 8;
        } while (uVar14 < 2);
        pvVar7 = (void *)(*(longlong *)(*(longlong *)(param_1 + 0x38) + -8 + uVar1 * 8) +
                         *(longlong *)(param_1 + 0x10));
        memmove((void *)(lVar11 + 4 + param_2),pvVar7,
                (*(longlong *)(*(longlong *)(param_1 + 0x38) + uVar1 * 8) - (longlong)pvVar7) +
                *(longlong *)(param_1 + 0x10));
        uVar1 = uVar1 + 1;
        lVar11 = lVar11 + 4 + uVar10;
      } while (uVar1 < uVar9);
    }
    uVar9 = uVar8;
    do {
      *(undefined1 *)((int)lVar11 + param_2 + uVar9) = uVar4;
      uVar9 = uVar9 + 1;
      uVar4 = 0;
    } while (uVar9 < 2);
    lVar11 = lVar11 + 2;
    uVar9 = (*(longlong *)(param_1 + 0x18) -
            *(longlong *)(*(longlong *)(param_1 + 0x38) + -8 + uVar1 * 8)) -
            *(longlong *)(param_1 + 0x10);
    uVar14 = uVar9;
    do {
      *(char *)((int)lVar11 + param_2 + uVar8) = (char)uVar14;
      uVar8 = uVar8 + 1;
      uVar14 = uVar14 >> 8;
    } while (uVar8 < 2);
    pvVar7 = (void *)(*(longlong *)(*(longlong *)(param_1 + 0x38) + -8 + uVar1 * 8) +
                     *(longlong *)(param_1 + 0x10));
    uVar1 = *(longlong *)(param_1 + 0x18) - (longlong)pvVar7;
  }
  memmove((void *)(lVar11 + 2 + param_2),pvVar7,uVar1);
  return lVar11 + 2 + uVar9;
}

