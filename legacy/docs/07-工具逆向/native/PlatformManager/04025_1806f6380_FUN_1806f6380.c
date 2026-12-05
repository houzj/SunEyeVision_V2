
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined8 * FUN_1806f6380(undefined8 *param_1,ulonglong param_2)

{
  longlong lVar1;
  longlong *plVar2;
  undefined8 *puVar3;
  ulonglong uVar4;
  undefined8 *puVar5;
  longlong unaff_GS_OFFSET;
  
  lVar1 = *(longlong *)(*(longlong *)(unaff_GS_OFFSET + 0x58) + (ulonglong)__tls_index * 8);
  plVar2 = (longlong *)param_1[1];
  puVar5 = (undefined8 *)(lVar1 + 8);
  do {
    if (plVar2 == (longlong *)0x0) {
code_r0x0001806f63d2:
      uVar4 = param_1[7];
      if ((plVar2 != (longlong *)0x0) &&
         (uVar4 = plVar2[3] * 2, (ulonglong)param_1[8] < (ulonglong)(plVar2[3] * 2))) {
        uVar4 = param_1[8];
      }
      if (uVar4 - 0x20 < param_2) {
        uVar4 = param_2 + 0x20;
      }
      puVar3 = (undefined8 *)(*(code *)param_1[0xb])(uVar4);
      puVar3[2] = param_2 + 0x20;
      puVar3[3] = uVar4;
      *puVar3 = puVar5;
      func_0x0001806e5a40(param_1 + 5);
      puVar3[1] = param_1[1];
      param_1[1] = puVar3;
      if (puVar3[3] != puVar3[2]) {
        param_1[2] = puVar3;
      }
      func_0x0001806e5b40(param_1 + 5);
      *(undefined8 **)(lVar1 + 0x10) = puVar3;
      *puVar5 = *param_1;
      return puVar3 + 4;
    }
    if ((undefined8 *)*plVar2 == puVar5) {
      if ((plVar2 != (longlong *)0x0) && (param_2 <= (ulonglong)(plVar2[3] - plVar2[2]))) {
        *(longlong **)(lVar1 + 0x10) = plVar2;
        *puVar5 = *param_1;
        param_1[2] = plVar2;
        lVar1 = plVar2[2];
        plVar2[2] = lVar1 + param_2;
        return (undefined8 *)((longlong)plVar2 + lVar1);
      }
      goto code_r0x0001806f63d2;
    }
    plVar2 = (longlong *)plVar2[1];
  } while( true );
}

