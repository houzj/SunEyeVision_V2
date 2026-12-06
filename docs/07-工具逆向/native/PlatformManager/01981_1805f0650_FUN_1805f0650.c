
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805f0650(longlong param_1,undefined8 *param_2)

{
  longlong lVar1;
  char cVar2;
  ulonglong uVar3;
  ulonglong uVar4;
  longlong *plVar5;
  longlong *plVar6;
  uint uVar7;
  undefined8 *puVar8;
  undefined8 *puVar9;
  longlong *plVar10;
  ulonglong uVar11;
  undefined1 auStack_78 [32];
  longlong lStack_58;
  undefined8 uStack_50;
  undefined8 auStack_48 [3];
  ulonglong uStack_30;
  ulonglong uStack_28;
  
  uStack_50 = 0xfffffffffffffffe;
  uStack_28 = _DAT_1808559e0 ^ (ulonglong)auStack_78;
  lVar1 = param_1 + 0x7d3c0;
  lStack_58 = lVar1;
  if (lVar1 != 0) {
    EnterCriticalSection(lVar1);
  }
  plVar10 = (longlong *)**(longlong **)(param_1 + 0x7d3e8);
  if (plVar10 != *(longlong **)(param_1 + 0x7d3e8)) {
    do {
      puVar8 = (undefined8 *)FUN_1806a4f90(plVar10[5],auStack_48);
      uVar3 = puVar8[2];
      if (0xf < (ulonglong)puVar8[3]) {
        puVar8 = (undefined8 *)*puVar8;
      }
      uVar4 = param_2[2];
      puVar9 = param_2;
      if (0xf < (ulonglong)param_2[3]) {
        puVar9 = (undefined8 *)*param_2;
      }
      uVar11 = uVar3;
      if (uVar4 < uVar3) {
        uVar11 = uVar4;
      }
      if (uVar11 == 0) {
        uVar7 = 0;
      }
      else {
        uVar7 = func_0x00018074660a(puVar9,puVar8);
      }
      if (uVar7 == 0) {
        if (uVar4 < uVar3) {
          uVar7 = 0xffffffff;
        }
        else {
          uVar7 = (uint)(uVar4 != uVar3);
        }
      }
      if (0xf < uStack_30) {
        __3_YAXPEAX_Z(auStack_48[0]);
      }
      if (uVar7 == 0) break;
      if (*(char *)((longlong)plVar10 + 0x19) == '\0') {
        plVar5 = (longlong *)plVar10[2];
        if (*(char *)((longlong)plVar5 + 0x19) == '\0') {
          cVar2 = *(char *)(*plVar5 + 0x19);
          plVar10 = plVar5;
          plVar5 = (longlong *)*plVar5;
          while (cVar2 == '\0') {
            cVar2 = *(char *)(*plVar5 + 0x19);
            plVar10 = plVar5;
            plVar5 = (longlong *)*plVar5;
          }
        }
        else {
          cVar2 = *(char *)(plVar10[1] + 0x19);
          plVar6 = (longlong *)plVar10[1];
          plVar5 = plVar10;
          while ((plVar10 = plVar6, cVar2 == '\0' && (plVar5 == (longlong *)plVar10[2]))) {
            cVar2 = *(char *)(plVar10[1] + 0x19);
            plVar6 = (longlong *)plVar10[1];
            plVar5 = plVar10;
          }
        }
      }
    } while (plVar10 != *(longlong **)(param_1 + 0x7d3e8));
  }
  if (lVar1 != 0) {
    LeaveCriticalSection(lVar1);
  }
  FUN_180745b60(uStack_28 ^ (ulonglong)auStack_78);
  return;
}

