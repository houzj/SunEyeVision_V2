
longlong FUN_180697080(ulonglong *param_1,longlong param_2,longlong param_3,longlong param_4)

{
  undefined1 *puVar1;
  ulonglong *puVar2;
  longlong lVar3;
  ulonglong uVar4;
  ulonglong uVar5;
  
  if (param_2 != 0) {
    if (param_4 == 0) {
      return 0;
    }
    uVar4 = param_3 + 7U & 0xfffffffffffffff8;
    uVar5 = param_4 + 7U & 0xfffffffffffffff8;
    if (uVar4 < uVar5) {
      puVar2 = (ulonglong *)*param_1;
      if ((param_2 != (puVar2[1] - uVar4) + 0x18 + (longlong)puVar2) ||
         (uVar5 = puVar2[1] + (uVar5 - uVar4), *puVar2 < uVar5)) {
        lVar3 = FUN_1805fdc00(param_1);
        if (lVar3 != 0) {
          if (uVar4 != 0) {
            func_0x000180746604(lVar3,param_2,uVar4);
          }
          return lVar3;
        }
        return 0;
      }
      puVar2[1] = uVar5;
    }
    return param_2;
  }
  if (param_4 == 0) {
    return 0;
  }
  puVar2 = (ulonglong *)*param_1;
  uVar5 = param_4 + 7U & 0xfffffffffffffff8;
  if ((puVar2 != (ulonglong *)0x0) && (puVar2[1] + uVar5 <= *puVar2)) {
code_r0x0001805fdc94:
    uVar4 = *param_1;
    lVar3 = *(longlong *)(uVar4 + 8);
    *(ulonglong *)(uVar4 + 8) = lVar3 + uVar5;
    return uVar4 + 0x18 + lVar3;
  }
  uVar4 = uVar5;
  if (uVar5 < param_1[1]) {
    uVar4 = param_1[1];
  }
  if (param_1[3] == 0) {
    puVar1 = (undefined1 *)__2_YAPEAX_K_Z();
    if (puVar1 != (undefined1 *)0x0) {
      *puVar1 = 0;
    }
    param_1[3] = (ulonglong)puVar1;
    param_1[4] = (ulonglong)puVar1;
  }
  if (uVar4 != 0xffffffffffffffe8) {
    puVar2 = (ulonglong *)malloc();
    if (puVar2 != (ulonglong *)0x0) {
      *puVar2 = uVar4;
      puVar2[1] = 0;
      puVar2[2] = *param_1;
      *param_1 = (ulonglong)puVar2;
      goto code_r0x0001805fdc94;
    }
  }
  return 0;
}

