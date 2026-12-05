
ushort * FUN_1800dc190(ushort *param_1,ushort *param_2,ushort *param_3)

{
  ulonglong uVar1;
  ulonglong uVar2;
  ushort *puVar3;
  ushort *puVar4;
  uint uVar5;
  ulonglong uVar6;
  
  if (param_1 == param_2) {
    return param_1;
  }
  uVar1 = *(ulonglong *)(param_3 + 8);
  do {
    puVar4 = param_3;
    if (7 < *(ulonglong *)(param_3 + 0xc)) {
      puVar4 = *(ushort **)param_3;
    }
    uVar2 = *(ulonglong *)(param_1 + 8);
    puVar3 = param_1;
    if (7 < *(ulonglong *)(param_1 + 0xc)) {
      puVar3 = *(ushort **)param_1;
    }
    uVar6 = uVar1;
    if (uVar2 < uVar1) {
      uVar6 = uVar2;
    }
    for (; uVar6 != 0; uVar6 = uVar6 - 1) {
      if (*puVar3 != *puVar4) {
        uVar5 = 1;
        if (*puVar3 < *puVar4) {
          uVar5 = 0xffffffff;
        }
        goto LAB_1800dc1f3;
      }
      puVar3 = puVar3 + 1;
      puVar4 = puVar4 + 1;
    }
    uVar5 = 0;
LAB_1800dc1f3:
    if (uVar5 == 0) {
      if (uVar1 <= uVar2) {
        uVar5 = (uint)(uVar2 != uVar1);
        goto LAB_1800dc208;
      }
    }
    else {
LAB_1800dc208:
      if (uVar5 == 0) {
        return param_1;
      }
    }
    param_1 = param_1 + 0x10;
    if (param_1 == param_2) {
      return param_1;
    }
  } while( true );
}

