
undefined8 FUN_180738420(longlong param_1,undefined8 param_2)

{
  int iVar1;
  int iVar2;
  ulonglong uVar3;
  longlong lVar4;
  longlong lVar5;
  ulonglong uVar7;
  longlong lVar8;
  ulonglong uVar9;
  longlong lVar10;
  ulonglong uStackX_18;
  undefined8 uStackX_20;
  longlong lVar6;
  
  lVar10 = 0;
  iVar1 = func_0x00018073b8f0(param_1,param_2,0,2);
  if (iVar1 != 0) {
    return 0;
  }
  uVar3 = FUN_18073b920(param_1,param_2);
  uVar9 = 0xffff;
  if (uVar3 < 0xffff) {
    uVar9 = uVar3;
  }
  uStackX_18 = uVar3;
  lVar4 = malloc(0x404);
  if (lVar4 != 0) {
    uVar7 = 4;
    if (4 < uVar9) {
      while( true ) {
        uVar7 = uVar7 + 0x400;
        if (uVar9 < uVar7) {
          uVar7 = uVar9;
        }
        lVar8 = uVar3 - uVar7;
        if (uVar3 - lVar8 < 0x405) {
          iVar1 = (int)uVar3 - (int)lVar8;
        }
        else {
          iVar1 = 0x404;
        }
        iVar2 = func_0x00018073b8f0(param_1,param_2,lVar8,0);
        if ((iVar2 != 0) ||
           (iVar2 = (**(code **)(param_1 + 8))(*(undefined8 *)(param_1 + 0x38),param_2,lVar4),
           iVar2 != iVar1)) break;
        iVar1 = iVar1 + -3;
        lVar6 = (longlong)iVar1;
        if (0 < iVar1) {
          do {
            lVar5 = lVar6 + -1;
            iVar1 = iVar1 + -1;
            if ((((*(char *)(lVar5 + lVar4) == 'P') && (*(char *)(lVar6 + lVar4) == 'K')) &&
                (*(char *)(lVar6 + 1 + lVar4) == '\x06')) && (*(char *)(lVar6 + 2 + lVar4) == '\a'))
            {
              lVar10 = iVar1 + lVar8;
              if (lVar10 != 0) goto code_r0x000180738551;
              break;
            }
            lVar6 = lVar5;
          } while (0 < lVar5);
        }
        uVar3 = uStackX_18;
        if (uVar9 <= uVar7) break;
      }
    }
code_r0x000180738551:
    free(lVar4);
    if ((((lVar10 != 0) && (iVar1 = func_0x00018073b8f0(param_1,param_2,lVar10,0), iVar1 == 0)) &&
        ((iVar1 = FUN_180738700(param_1,param_2,&uStackX_18), iVar1 == 0 &&
         ((iVar1 = FUN_180738700(param_1,param_2,&uStackX_18), iVar1 == 0 && ((int)uStackX_18 == 0))
         )))) && ((iVar1 = FUN_1807387d0(param_1,param_2,&uStackX_20), iVar1 == 0 &&
                  ((((iVar1 = FUN_180738700(param_1,param_2,&uStackX_18), iVar1 == 0 &&
                     ((int)uStackX_18 == 1)) &&
                    (iVar1 = func_0x00018073b8f0(param_1,param_2,uStackX_20,0), iVar1 == 0)) &&
                   (iVar1 = FUN_180738700(param_1,param_2,&uStackX_18), iVar1 == 0)))))) {
      if ((int)uStackX_18 == 0x6064b50) {
        return uStackX_20;
      }
      return 0;
    }
  }
  return 0;
}

