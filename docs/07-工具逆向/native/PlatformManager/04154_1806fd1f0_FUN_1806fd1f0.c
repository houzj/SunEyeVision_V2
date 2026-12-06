
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806fd1f0(longlong param_1)

{
  undefined4 uVar1;
  int *piVar2;
  longlong *plVar3;
  longlong *plVar4;
  undefined8 uVar5;
  longlong lVar6;
  int iVar7;
  bool bVar8;
  undefined1 auStack_98 [32];
  int aiStack_78 [2];
  longlong alStack_70 [4];
  undefined8 *puStack_50;
  undefined4 uStack_48;
  undefined1 auStack_40 [48];
  ulonglong uStack_10;
  
  uStack_10 = _DAT_1808559e0 ^ (ulonglong)auStack_98;
  uStack_48 = 0;
  if (*(longlong *)(param_1 + 0x10) != 0) {
    FUN_1806f90e0();
  }
  if (*(char *)(param_1 + 0x44) == '\0') {
    iVar7 = (int)**(undefined8 **)(param_1 + 0x48);
  }
  else {
    iVar7 = (int)(*(undefined8 **)(param_1 + 0x48))[1];
  }
  if (iVar7 != 0) {
    FUN_1806feec0(param_1 + 0x38,aiStack_78);
    if (aiStack_78[0] == 1) {
      uVar5 = puStack_50[4];
    }
    else {
      uVar5 = *(undefined8 *)(alStack_70[0] + 0x10);
    }
    FUN_1807002f0(uVar5);
    if (aiStack_78[0] == 1) {
      lVar6 = puStack_50[4];
    }
    else {
      lVar6 = *(longlong *)(alStack_70[0] + 0x10);
    }
    uVar1 = FUN_1807003a0(lVar6 + 0x10);
    switch(uVar1) {
    case 1:
    case 3:
    case 6:
    case 8:
      break;
    case 2:
    case 4:
    case 5:
      break;
    case 7:
      break;
    case 9:
      break;
    case 10:
code_r0x0001806fd310:
      piVar2 = (int *)FUN_1806ff450(param_1 + 0x38,auStack_40);
      if (aiStack_78[0] == *piVar2) {
        if (aiStack_78[0] == 0) break;
        if (aiStack_78[0] == 1) {
          bVar8 = puStack_50 == *(undefined8 **)(piVar2 + 10);
        }
        else {
          bVar8 = alStack_70[0] == *(longlong *)(piVar2 + 2);
        }
        if (bVar8) break;
      }
      if (aiStack_78[0] == 1) {
        lVar6 = puStack_50[4];
      }
      else {
        lVar6 = *(longlong *)(alStack_70[0] + 0x10);
      }
      plVar3 = (longlong *)FUN_1806fbb90(lVar6 + 0x10);
      plVar4 = (longlong *)(**(code **)(*plVar3 + 0xa8))(plVar3);
      (**(code **)(*plVar4 + 0x18))(plVar4,plVar3);
      if (aiStack_78[0] == 1) {
        puStack_50 = (undefined8 *)*puStack_50;
      }
      else {
        FUN_1806fa360(alStack_70);
      }
      goto code_r0x0001806fd310;
    }
  }
  FUN_180745b60(uStack_10 ^ (ulonglong)auStack_98);
  return;
}

