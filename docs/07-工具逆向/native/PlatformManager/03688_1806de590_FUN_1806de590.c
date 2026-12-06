
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806de590(undefined8 param_1,undefined8 *param_2,undefined8 param_3,undefined8 param_4)

{
  ulonglong uVar1;
  undefined8 *puVar2;
  undefined8 uVar3;
  uint uVar4;
  ulonglong uVar6;
  undefined1 auStack_b8 [32];
  undefined *puStack_98;
  undefined8 uStack_88;
  undefined1 uStack_80;
  undefined7 uStack_7f;
  undefined8 uStack_70;
  ulonglong uStack_68;
  undefined8 auStack_60 [3];
  ulonglong uStack_48;
  ulonglong uStack_40;
  ulonglong uVar5;
  
  uStack_88 = 0xfffffffffffffffe;
  uStack_40 = _DAT_1808559e0 ^ (ulonglong)auStack_b8;
  if (param_2[2] == 0) {
    puStack_98 = &UNK_180765c68;
    FUN_1806c8860(param_1,param_3,param_4,0);
  }
  else {
    uVar5 = 0;
    uVar6 = uVar5;
    if (param_2[2] != 0) {
      do {
        uVar1 = param_2[3];
        puVar2 = param_2;
        if (0xf < uVar1) {
          puVar2 = (undefined8 *)*param_2;
        }
        if (*(char *)(uVar6 + (longlong)puVar2) < 'a') {
code_r0x0001806de630:
          puVar2 = param_2;
          if (0xf < uVar1) {
            puVar2 = (undefined8 *)*param_2;
          }
          if ('@' < *(char *)((longlong)puVar2 + uVar6)) {
            puVar2 = param_2;
            if (0xf < uVar1) {
              puVar2 = (undefined8 *)*param_2;
            }
            if (*(char *)((longlong)puVar2 + uVar6) < '[') goto code_r0x0001806de714;
          }
          puVar2 = param_2;
          if (0xf < uVar1) {
            puVar2 = (undefined8 *)*param_2;
          }
          if ('/' < *(char *)((longlong)puVar2 + uVar6)) {
            puVar2 = param_2;
            if (0xf < uVar1) {
              puVar2 = (undefined8 *)*param_2;
            }
            if (*(char *)((longlong)puVar2 + uVar6) < ':') goto code_r0x0001806de714;
          }
          puVar2 = param_2;
          if (0xf < uVar1) {
            puVar2 = (undefined8 *)*param_2;
          }
          if (*(char *)((longlong)puVar2 + uVar6) != '_') {
            uVar3 = FUN_1805fb7b0(auStack_60,&UNK_1807ec9e8,param_2);
            puStack_98 = (undefined *)FUN_180583260(&uStack_80,uVar3,&UNK_180765c78);
            FUN_1806c8710(param_1,param_3,param_4,0);
            if (0xf < uStack_68) {
              func_0x000180745cac(CONCAT71(uStack_7f,uStack_80));
            }
            uStack_68 = 0xf;
            uStack_70 = 0;
            uStack_80 = 0;
            if (0xf < uStack_48) {
              func_0x000180745cac(auStack_60[0]);
            }
          }
        }
        else {
          puVar2 = param_2;
          if (0xf < uVar1) {
            puVar2 = (undefined8 *)*param_2;
          }
          if ('z' < *(char *)((longlong)puVar2 + uVar6)) goto code_r0x0001806de630;
        }
code_r0x0001806de714:
        uVar4 = (int)uVar5 + 1;
        uVar5 = (ulonglong)uVar4;
        uVar6 = uVar6 + 1;
      } while ((ulonglong)(longlong)(int)uVar4 < (ulonglong)param_2[2]);
    }
  }
  FUN_180745b60(uStack_40 ^ (ulonglong)auStack_b8);
  return;
}

