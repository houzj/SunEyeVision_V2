
/* Library Function - Single Match
    _CRT_INIT
   
   Library: Visual Studio 2012 Release */

undefined8 _CRT_INIT(undefined8 param_1,int param_2,undefined8 param_3)

{
  bool bVar1;
  longlong lVar2;
  int iVar3;
  BOOL BVar4;
  longlong lVar5;
  longlong *_Memory;
  longlong *plVar6;
  longlong *plVar7;
  PVOID pvVar8;
  code *pcVar9;
  longlong *plVar10;
  longlong *plVar11;
  bool bVar12;
  
  bVar1 = false;
  if (param_2 == 0) {
    if (DAT_1802b1f94 < 1) {
      return 0;
    }
    DAT_1802b1f94 = DAT_1802b1f94 + -1;
    do {
      lVar5 = 0;
      LOCK();
      bVar12 = DAT_1802b4650 == 0;
      lVar2 = *(longlong *)((longlong)Self + 8);
      if (!bVar12) {
        lVar5 = DAT_1802b4650;
        lVar2 = DAT_1802b4650;
      }
      DAT_1802b4650 = lVar2;
      UNLOCK();
      if (bVar12) goto LAB_1801e91b3;
    } while (lVar5 != *(longlong *)((longlong)Self + 8));
    bVar1 = true;
LAB_1801e91b3:
    if (DAT_1802b4658 == 2) {
      _Memory = DecodePointer(DAT_1802b4670);
      if (_Memory != (longlong *)0x0) {
        plVar6 = DecodePointer(DAT_1802b4668);
        plVar7 = plVar6;
        while (plVar6 = plVar6 + -1, _Memory <= plVar6) {
          if ((*plVar6 != 0) && (pvVar8 = EncodePointer((PVOID)0x0), (PVOID)*plVar6 != pvVar8)) {
            pcVar9 = DecodePointer((PVOID)*plVar6);
            pvVar8 = EncodePointer((PVOID)0x0);
            *plVar6 = (longlong)pvVar8;
            (*pcVar9)();
            plVar10 = DecodePointer(DAT_1802b4670);
            plVar11 = DecodePointer(DAT_1802b4668);
            if ((_Memory != plVar10) || (plVar7 != plVar11)) {
              plVar6 = plVar11;
              _Memory = plVar10;
              plVar7 = plVar11;
            }
          }
        }
        if (_Memory != (longlong *)0xffffffffffffffff) {
          free(_Memory);
        }
        DAT_1802b4668 = EncodePointer((PVOID)0x0);
        DAT_1802b4670 = DAT_1802b4668;
      }
      DAT_1802b4658 = 0;
      if (!bVar1) {
        LOCK();
        DAT_1802b4650 = 0;
        UNLOCK();
      }
    }
    else {
      _amsg_exit(0x1f);
    }
  }
  else if (param_2 == 1) {
    bVar1 = false;
    do {
      lVar5 = 0;
      LOCK();
      bVar12 = DAT_1802b4650 == 0;
      lVar2 = *(longlong *)((longlong)Self + 8);
      if (!bVar12) {
        lVar5 = DAT_1802b4650;
        lVar2 = DAT_1802b4650;
      }
      DAT_1802b4650 = lVar2;
      UNLOCK();
      if (bVar12) goto LAB_1801e92d9;
    } while (lVar5 != *(longlong *)((longlong)Self + 8));
    bVar1 = true;
LAB_1801e92d9:
    if (DAT_1802b4658 == 0) {
      DAT_1802b4658 = 1;
      iVar3 = _initterm_e(&DAT_180204af0,&DAT_180204b08);
      if (iVar3 != 0) {
        return 0;
      }
      _initterm(&DAT_180204a28,&DAT_180204ae8);
      DAT_1802b4658 = 2;
    }
    else {
      _amsg_exit(0x1f);
    }
    if (!bVar1) {
      LOCK();
      DAT_1802b4650 = 0;
      UNLOCK();
    }
    if ((DAT_1802b4660 != (code *)0x0) &&
       (BVar4 = _IsNonwritableInCurrentImage((PBYTE)&DAT_1802b4660), BVar4 != 0)) {
      (*DAT_1802b4660)(param_1,2,param_3);
    }
    DAT_1802b1f94 = DAT_1802b1f94 + 1;
  }
  return 1;
}

