
longlong * FUN_180090910(longlong param_1,longlong *param_2,longlong *param_3,byte param_4)

{
  ulonglong *puVar1;
  ulonglong uVar2;
  longlong lVar3;
  int iVar4;
  longlong lVar5;
  longlong lVar6;
  
  lVar5 = param_3[1] + *param_3;
  puVar1 = *(ulonglong **)(param_1 + 0x40);
  uVar2 = *puVar1;
  if ((uVar2 != 0) && (*(ulonglong *)(param_1 + 0x68) < uVar2)) {
    *(ulonglong *)(param_1 + 0x68) = uVar2;
  }
  lVar3 = *(longlong *)_BADOFF_exref;
  lVar6 = lVar5;
  if (lVar5 != lVar3) {
    lVar6 = lVar3;
    if (((param_4 & 1) == 0) || (**(longlong **)(param_1 + 0x38) == 0)) {
      if (((param_4 & 2) != 0) &&
         (((*puVar1 != 0 && (-1 < lVar5)) &&
          (lVar5 <= *(longlong *)(param_1 + 0x68) - **(longlong **)(param_1 + 0x18))))) {
        iVar4 = ((int)**(longlong **)(param_1 + 0x18) - (int)*puVar1) + (int)lVar5;
        **(int **)(param_1 + 0x58) = **(int **)(param_1 + 0x58) - iVar4;
        **(longlong **)(param_1 + 0x40) = **(longlong **)(param_1 + 0x40) + (longlong)iVar4;
        lVar6 = lVar5;
      }
    }
    else if ((-1 < lVar5) &&
            (lVar5 <= *(longlong *)(param_1 + 0x68) - **(longlong **)(param_1 + 0x18))) {
      iVar4 = ((int)**(longlong **)(param_1 + 0x18) - (int)**(longlong **)(param_1 + 0x38)) +
              (int)lVar5;
      **(int **)(param_1 + 0x50) = **(int **)(param_1 + 0x50) - iVar4;
      **(longlong **)(param_1 + 0x38) = **(longlong **)(param_1 + 0x38) + (longlong)iVar4;
      lVar6 = lVar5;
      if ((param_4 & 2) != 0) {
        lVar3 = **(longlong **)(param_1 + 0x40);
        if (lVar3 != 0) {
          iVar4 = **(int **)(param_1 + 0x58);
          lVar6 = **(longlong **)(param_1 + 0x38);
          **(longlong **)(param_1 + 0x40) = lVar6;
          **(int **)(param_1 + 0x58) = (iVar4 + (int)lVar3) - (int)lVar6;
          lVar6 = lVar5;
        }
      }
    }
  }
  *param_2 = lVar6;
  param_2[1] = 0;
  *(undefined4 *)(param_2 + 2) = 0;
  return param_2;
}

