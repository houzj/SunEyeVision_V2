
void FUN_180581a40(ulonglong *param_1,ulonglong param_2)

{
  ulonglong uVar1;
  ulonglong uVar2;
  undefined2 *puVar3;
  undefined8 uVar4;
  
  uVar4 = 0xfffffffffffffffe;
  uVar1 = param_1[1];
  if ((param_2 < uVar1) && (uVar2 = *param_1, uVar2 <= param_2)) {
    if (uVar1 == param_1[2]) {
      FUN_1805829b0(param_1);
    }
    uVar1 = *param_1;
    puVar3 = (undefined2 *)param_1[1];
    if (puVar3 != (undefined2 *)0x0) {
      *(undefined8 *)(puVar3 + 0xc) = 7;
      *(undefined8 *)(puVar3 + 8) = 0;
      *puVar3 = 0;
      FUN_180582500(puVar3,(param_2 - uVar2 & 0xffffffffffffffe0) + uVar1,0,0xffffffffffffffff,uVar4
                   );
    }
  }
  else {
    if (uVar1 == param_1[2]) {
      FUN_1805829b0(param_1);
    }
    puVar3 = (undefined2 *)param_1[1];
    if (puVar3 != (undefined2 *)0x0) {
      *(undefined8 *)(puVar3 + 0xc) = 7;
      *(undefined8 *)(puVar3 + 8) = 0;
      *puVar3 = 0;
      FUN_180582500(puVar3,param_2,0,0xffffffffffffffff,uVar4);
    }
  }
  param_1[1] = param_1[1] + 0x20;
  return;
}

