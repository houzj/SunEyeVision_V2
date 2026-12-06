
longlong FUN_1805fdc00(ulonglong *param_1,longlong param_2)

{
  longlong lVar1;
  undefined1 *puVar2;
  ulonglong *puVar3;
  ulonglong uVar4;
  ulonglong uVar5;
  
  if (param_2 == 0) {
    return 0;
  }
  puVar3 = (ulonglong *)*param_1;
  uVar5 = param_2 + 7U & 0xfffffffffffffff8;
  if ((puVar3 != (ulonglong *)0x0) && (puVar3[1] + uVar5 <= *puVar3)) {
code_r0x0001805fdc94:
    uVar4 = *param_1;
    lVar1 = *(longlong *)(uVar4 + 8);
    *(ulonglong *)(uVar4 + 8) = lVar1 + uVar5;
    return uVar4 + 0x18 + lVar1;
  }
  uVar4 = uVar5;
  if (uVar5 < param_1[1]) {
    uVar4 = param_1[1];
  }
  if (param_1[3] == 0) {
    puVar2 = (undefined1 *)__2_YAPEAX_K_Z();
    if (puVar2 != (undefined1 *)0x0) {
      *puVar2 = 0;
    }
    param_1[3] = (ulonglong)puVar2;
    param_1[4] = (ulonglong)puVar2;
  }
  if (uVar4 != 0xffffffffffffffe8) {
    puVar3 = (ulonglong *)malloc();
    if (puVar3 != (ulonglong *)0x0) {
      *puVar3 = uVar4;
      puVar3[1] = 0;
      puVar3[2] = *param_1;
      *param_1 = (ulonglong)puVar3;
      goto code_r0x0001805fdc94;
    }
  }
  return 0;
}

