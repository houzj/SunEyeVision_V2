
longlong FUN_1807362a0(longlong param_1,undefined8 param_2)

{
  int iVar1;
  int iVar2;
  ulonglong uVar3;
  longlong lVar4;
  longlong lVar5;
  ulonglong uVar7;
  longlong lVar8;
  longlong lVar9;
  ulonglong uVar10;
  longlong lVar6;
  
  lVar9 = 0;
  iVar1 = func_0x00018073b8f0(param_1,param_2,0,2);
  if (iVar1 != 0) {
    return 0;
  }
  uVar3 = FUN_18073b920(param_1,param_2);
  uVar10 = 0xffff;
  if (uVar3 < 0xffff) {
    uVar10 = uVar3;
  }
  lVar4 = malloc(0x404);
  if (lVar4 == 0) {
    return 0;
  }
  uVar7 = 4;
  if (4 < uVar10) {
    while( true ) {
      uVar7 = uVar7 + 0x400;
      if (uVar10 < uVar7) {
        uVar7 = uVar10;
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
              (*(char *)(lVar6 + 1 + lVar4) == '\x05')) && (*(char *)(lVar6 + 2 + lVar4) == '\x06'))
          {
            lVar9 = iVar1 + lVar8;
            if (lVar9 != 0) goto DAT_1807363f2;
            break;
          }
          lVar6 = lVar5;
        } while (0 < lVar5);
      }
      if (uVar10 <= uVar7) break;
    }
  }
DAT_1807363f2:
  free(lVar4);
  return lVar9;
}

