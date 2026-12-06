
void FUN_180700690(undefined8 *param_1,undefined1 *param_2,undefined1 *param_3,undefined8 param_4)

{
  undefined1 uVar1;
  ulonglong uVar2;
  char cVar3;
  undefined8 *puVar4;
  ulonglong uVar5;
  longlong lVar6;
  
  uVar5 = (longlong)param_3 - (longlong)param_2;
  uVar2 = param_1[2];
  if (((uVar2 <= uVar5) && (param_1[3] != uVar5)) &&
     (cVar3 = FUN_180578080(param_1,uVar5,1,param_4,0xfffffffffffffffe), cVar3 != '\0')) {
    param_1[2] = uVar2;
    puVar4 = param_1;
    if (0xf < (ulonglong)param_1[3]) {
      puVar4 = (undefined8 *)*param_1;
    }
    *(undefined1 *)((longlong)puVar4 + uVar2) = 0;
  }
  do {
    if (param_2 == param_3) {
      return;
    }
    uVar1 = *param_2;
    lVar6 = param_1[2];
    if (-lVar6 - 1U < 2) {
      __Xlength_error_std__YAXPEBD_Z(&UNK_1807c5848);
    }
    uVar2 = lVar6 + 1;
    if (uVar2 == 0xffffffffffffffff) {
      __Xlength_error_std__YAXPEBD_Z(&UNK_1807c5848);
    }
    if ((ulonglong)param_1[3] < uVar2) {
      FUN_180578230(param_1,uVar2);
      if (uVar2 != 0) {
code_r0x000180700779:
        puVar4 = param_1;
        if (0xf < (ulonglong)param_1[3]) {
          puVar4 = (undefined8 *)*param_1;
        }
        *(undefined1 *)((longlong)puVar4 + param_1[2]) = uVar1;
        param_1[2] = uVar2;
        puVar4 = param_1;
        if (0xf < (ulonglong)param_1[3]) {
          puVar4 = (undefined8 *)*param_1;
        }
        *(undefined1 *)((longlong)puVar4 + uVar2) = 0;
      }
    }
    else {
      if (uVar2 != 0) goto code_r0x000180700779;
      param_1[2] = 0;
      puVar4 = param_1;
      if (0xf < (ulonglong)param_1[3]) {
        puVar4 = (undefined8 *)*param_1;
      }
      *(undefined1 *)puVar4 = 0;
    }
    param_2 = param_2 + 1;
  } while( true );
}

