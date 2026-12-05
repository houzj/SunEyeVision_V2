
/* WARNING: Removing unreachable block (ram,0x000180581d2a) */

undefined8 *
FUN_1806c86c0(longlong param_1,undefined8 param_2,undefined8 param_3,undefined8 *param_4)

{
  ulonglong uVar1;
  code *pcVar2;
  undefined8 *puVar3;
  undefined8 *puVar4;
  ulonglong uVar5;
  
  if (*(longlong *)(param_1 + 0x18) != 0) {
    FUN_180581e20(param_1 + 8,&UNK_180767698);
  }
  puVar3 = (undefined8 *)(param_1 + 8);
  uVar5 = 0xffffffffffffffff;
  if (param_4[2] != 0xffffffffffffffff) {
    uVar5 = param_4[2];
  }
  if (uVar5 < -*(longlong *)(param_1 + 0x18) - 1U) {
    if (uVar5 != 0) {
      uVar1 = *(longlong *)(param_1 + 0x18) + uVar5;
      if (uVar1 == 0xffffffffffffffff) {
        __Xlength_error_std__YAXPEBD_Z(&UNK_1807c5848);
        pcVar2 = (code *)swi(3);
        puVar3 = (undefined8 *)(*pcVar2)();
        return puVar3;
      }
      if (*(ulonglong *)(param_1 + 0x20) < uVar1) {
        FUN_180578230(puVar3,uVar1);
        if (uVar1 == 0) {
          return puVar3;
        }
      }
      else if (uVar1 == 0) {
        *(undefined8 *)(param_1 + 0x18) = 0;
        if (0xf < *(ulonglong *)(param_1 + 0x20)) {
          *(undefined1 *)*puVar3 = 0;
          return puVar3;
        }
        *(undefined1 *)puVar3 = 0;
        return puVar3;
      }
      if (0xf < (ulonglong)param_4[3]) {
        param_4 = (undefined8 *)*param_4;
      }
      puVar4 = puVar3;
      if (0xf < *(ulonglong *)(param_1 + 0x20)) {
        puVar4 = (undefined8 *)*puVar3;
      }
      if (uVar5 != 0) {
        func_0x000180746604((undefined1 *)((longlong)puVar4 + *(longlong *)(param_1 + 0x18)),param_4
                            ,uVar5);
      }
      *(ulonglong *)(param_1 + 0x18) = uVar1;
      puVar4 = puVar3;
      if (0xf < *(ulonglong *)(param_1 + 0x20)) {
        puVar4 = (undefined8 *)*puVar3;
      }
      *(undefined1 *)((longlong)puVar4 + uVar1) = 0;
    }
    return puVar3;
  }
  __Xlength_error_std__YAXPEBD_Z(&UNK_1807c5848);
  pcVar2 = (code *)swi(3);
  puVar3 = (undefined8 *)(*pcVar2)();
  return puVar3;
}

