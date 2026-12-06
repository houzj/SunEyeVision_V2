
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined8 * FUN_1806f62a0(longlong *param_1,undefined8 param_2,longlong param_3)

{
  longlong lVar1;
  longlong lVar2;
  undefined8 *puVar3;
  ulonglong uVar4;
  ulonglong uVar5;
  longlong *plVar6;
  longlong unaff_GS_OFFSET;
  
  uVar4 = param_3 + 7U & 0xfffffffffffffff8;
  if ((param_1[6] != 0) && ((code *)param_1[0x10] != (code *)0x0)) {
    (*(code *)param_1[0x10])(param_2,uVar4);
  }
  lVar1 = *(longlong *)(*(longlong *)(unaff_GS_OFFSET + 0x58) + (ulonglong)__tls_index * 8);
  plVar6 = (longlong *)(lVar1 + 8);
  if ((*plVar6 == *param_1) && (lVar1 = *(longlong *)(lVar1 + 0x10), lVar1 != 0)) {
    if (uVar4 <= (ulonglong)(*(longlong *)(lVar1 + 0x18) - *(longlong *)(lVar1 + 0x10))) {
      lVar2 = *(longlong *)(lVar1 + 0x10);
      *(ulonglong *)(lVar1 + 0x10) = lVar2 + uVar4;
      return (undefined8 *)(lVar2 + lVar1);
    }
  }
  else {
    puVar3 = (undefined8 *)param_1[2];
    if ((puVar3 != (undefined8 *)0x0) &&
       (((longlong *)*puVar3 == plVar6 &&
        (lVar1 = puVar3[2], uVar4 <= (ulonglong)(puVar3[3] - lVar1))))) {
      puVar3[2] = lVar1 + uVar4;
      return (undefined8 *)(lVar1 + (longlong)puVar3);
    }
  }
  lVar1 = *(longlong *)(*(longlong *)(unaff_GS_OFFSET + 0x58) + (ulonglong)__tls_index * 8);
  puVar3 = (undefined8 *)param_1[1];
  plVar6 = (longlong *)(lVar1 + 8);
  do {
    if (puVar3 == (undefined8 *)0x0) {
code_r0x0001806f63d2:
      uVar5 = param_1[7];
      if ((puVar3 != (undefined8 *)0x0) &&
         (uVar5 = puVar3[3] * 2, (ulonglong)param_1[8] < (ulonglong)(puVar3[3] * 2))) {
        uVar5 = param_1[8];
      }
      if (uVar5 - 0x20 < uVar4) {
        uVar5 = uVar4 + 0x20;
      }
      puVar3 = (undefined8 *)(*(code *)param_1[0xb])(uVar5);
      puVar3[2] = uVar4 + 0x20;
      puVar3[3] = uVar5;
      *puVar3 = plVar6;
      func_0x0001806e5a40(param_1 + 5);
      puVar3[1] = param_1[1];
      param_1[1] = (longlong)puVar3;
      if (puVar3[3] != puVar3[2]) {
        param_1[2] = (longlong)puVar3;
      }
      func_0x0001806e5b40(param_1 + 5);
      *(undefined8 **)(lVar1 + 0x10) = puVar3;
      *plVar6 = *param_1;
      return puVar3 + 4;
    }
    if ((longlong *)*puVar3 == plVar6) {
      if ((puVar3 != (undefined8 *)0x0) && (uVar4 <= (ulonglong)(puVar3[3] - puVar3[2]))) {
        *(undefined8 **)(lVar1 + 0x10) = puVar3;
        *plVar6 = *param_1;
        param_1[2] = (longlong)puVar3;
        lVar1 = puVar3[2];
        puVar3[2] = lVar1 + uVar4;
        return (undefined8 *)((longlong)puVar3 + lVar1);
      }
      goto code_r0x0001806f63d2;
    }
    puVar3 = (undefined8 *)puVar3[1];
  } while( true );
}

