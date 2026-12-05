
undefined8 FUN_18015e200(longlong param_1,undefined8 param_2)

{
  int iVar1;
  int iVar2;
  ulonglong uVar3;
  void *_Memory;
  longlong lVar4;
  ulonglong uVar6;
  longlong lVar7;
  ulonglong uVar8;
  longlong lVar9;
  ulonglong local_res18;
  undefined8 local_res20;
  longlong lVar5;
  
  lVar9 = 0;
  iVar1 = FUN_180163bf0(param_1,param_2,0,2);
  if (iVar1 != 0) {
    return 0;
  }
  uVar3 = FUN_180163c20(param_1,param_2);
  uVar8 = 0xffff;
  if (uVar3 < 0xffff) {
    uVar8 = uVar3;
  }
  local_res18 = uVar3;
  _Memory = malloc(0x404);
  if (_Memory != (void *)0x0) {
    uVar6 = 4;
    if (4 < uVar8) {
      while( true ) {
        uVar6 = uVar6 + 0x400;
        if (uVar8 < uVar6) {
          uVar6 = uVar8;
        }
        lVar7 = uVar3 - uVar6;
        if (uVar3 - lVar7 < 0x405) {
          iVar1 = (int)uVar3 - (int)lVar7;
        }
        else {
          iVar1 = 0x404;
        }
        iVar2 = FUN_180163bf0(param_1,param_2,lVar7,0);
        if ((iVar2 != 0) ||
           (iVar2 = (**(code **)(param_1 + 8))(*(undefined8 *)(param_1 + 0x38),param_2,_Memory),
           iVar2 != iVar1)) break;
        iVar1 = iVar1 + -3;
        lVar5 = (longlong)iVar1;
        if (0 < iVar1) {
          do {
            lVar4 = lVar5 + -1;
            iVar1 = iVar1 + -1;
            if ((((*(char *)(lVar4 + (longlong)_Memory) == 'P') &&
                 (*(char *)(lVar5 + (longlong)_Memory) == 'K')) &&
                (*(char *)(lVar5 + 1 + (longlong)_Memory) == '\x06')) &&
               (*(char *)(lVar5 + 2 + (longlong)_Memory) == '\a')) {
              lVar9 = iVar1 + lVar7;
              if (lVar9 != 0) goto LAB_18015e331;
              break;
            }
            lVar5 = lVar4;
          } while (0 < lVar4);
        }
        uVar3 = local_res18;
        if (uVar8 <= uVar6) break;
      }
    }
LAB_18015e331:
    free(_Memory);
    if ((((lVar9 != 0) && (iVar1 = FUN_180163bf0(param_1,param_2,lVar9,0), iVar1 == 0)) &&
        ((iVar1 = FUN_18015e470(param_1,param_2,&local_res18), iVar1 == 0 &&
         ((iVar1 = FUN_18015e470(param_1,param_2,&local_res18), iVar1 == 0 &&
          ((int)local_res18 == 0)))))) &&
       ((iVar1 = FUN_18015e540(param_1,param_2,&local_res20), iVar1 == 0 &&
        ((((iVar1 = FUN_18015e470(param_1,param_2,&local_res18), iVar1 == 0 &&
           ((int)local_res18 == 1)) &&
          (iVar1 = FUN_180163bf0(param_1,param_2,local_res20,0), iVar1 == 0)) &&
         (iVar1 = FUN_18015e470(param_1,param_2,&local_res18), iVar1 == 0)))))) {
      if ((int)local_res18 == 0x6064b50) {
        return local_res20;
      }
      return 0;
    }
  }
  return 0;
}

