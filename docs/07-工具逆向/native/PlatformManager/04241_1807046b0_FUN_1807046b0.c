
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1807046b0(longlong param_1,undefined8 *param_2,undefined8 param_3)

{
  char cVar1;
  ulonglong uVar2;
  ulonglong uVar3;
  longlong *plVar4;
  uint uVar5;
  undefined8 uVar6;
  longlong *plVar7;
  longlong *plVar8;
  undefined8 *puVar9;
  ulonglong uVar10;
  undefined1 auStack_98 [32];
  undefined4 auStack_78 [2];
  undefined8 uStack_70;
  undefined1 uStack_68;
  undefined7 uStack_67;
  undefined8 uStack_58;
  ulonglong uStack_50;
  ulonglong uStack_40;
  
  uStack_70 = 0xfffffffffffffffe;
  uStack_40 = _DAT_1808559e0 ^ (ulonglong)auStack_98;
  auStack_78[0] = 0;
  uVar6 = FUN_1807037e0(&uStack_68,param_2,auStack_78);
  plVar7 = (longlong *)FUN_180704e60(param_1 + 0x20,uVar6);
  if (0xf < uStack_50) {
    func_0x000180745cac(CONCAT71(uStack_67,uStack_68));
  }
  uStack_50 = 0xf;
  uStack_58 = 0;
  uStack_68 = 0;
  if (plVar7 != *(longlong **)(param_1 + 0x20)) {
    do {
      plVar8 = plVar7 + 4;
      uVar2 = param_2[2];
      puVar9 = param_2;
      if (0xf < (ulonglong)param_2[3]) {
        puVar9 = (undefined8 *)*param_2;
      }
      uVar3 = plVar7[6];
      if (0xf < (ulonglong)plVar7[7]) {
        plVar8 = (longlong *)*plVar8;
      }
      uVar10 = uVar2;
      if (uVar3 < uVar2) {
        uVar10 = uVar3;
      }
      if (uVar10 == 0) {
        uVar5 = 0;
      }
      else {
        uVar5 = func_0x00018074660a(plVar8,puVar9);
      }
      if (uVar5 == 0) {
        if (uVar3 < uVar2) break;
        uVar5 = (uint)(uVar3 != uVar2);
      }
      if (uVar5 != 0) break;
      FUN_1806e3fa0(param_3,plVar7 + 8);
      if (*(char *)((longlong)plVar7 + 0x19) == '\0') {
        plVar8 = (longlong *)plVar7[2];
        if (*(char *)((longlong)plVar8 + 0x19) == '\0') {
          cVar1 = *(char *)(*plVar8 + 0x19);
          plVar7 = plVar8;
          plVar8 = (longlong *)*plVar8;
          while (cVar1 == '\0') {
            cVar1 = *(char *)(*plVar8 + 0x19);
            plVar7 = plVar8;
            plVar8 = (longlong *)*plVar8;
          }
        }
        else {
          cVar1 = *(char *)(plVar7[1] + 0x19);
          plVar4 = (longlong *)plVar7[1];
          plVar8 = plVar7;
          while ((plVar7 = plVar4, cVar1 == '\0' && (plVar8 == (longlong *)plVar7[2]))) {
            cVar1 = *(char *)(plVar7[1] + 0x19);
            plVar4 = (longlong *)plVar7[1];
            plVar8 = plVar7;
          }
        }
      }
    } while (plVar7 != *(longlong **)(param_1 + 0x20));
  }
  FUN_180745b60(uStack_40 ^ (ulonglong)auStack_98);
  return;
}

