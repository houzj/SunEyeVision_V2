// rea decompile_all
// name: CMyAlgorithmManager::~CMyAlgorithmManager
// address: 0x18000cf90
// body: available
// range: 0x18000cf90-0x18000d470 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* public: virtual __cdecl CMyAlgorithmManager::~CMyAlgorithmManager(void) __ptr64 */

void __thiscall CMyAlgorithmManager::~CMyAlgorithmManager(CMyAlgorithmManager *this)

{
  longlong *plVar1;
  undefined8 *puVar2;
  longlong *plVar3;
  CMyAlgorithmManager *pCVar4;
  ulonglong *puVar5;
  longlong lVar6;
  undefined8 *puVar7;
  undefined8 ***pppuVar8;
  undefined1 auStack_78 [32];
  CMyAlgorithmManager *local_58;
  undefined8 local_50;
  undefined8 local_48;
  undefined8 **local_40 [2];
  undefined4 local_30;
  ulonglong local_28;
  ulonglong local_20;
  
                    /* 0xcf90  2  ??1CMyAlgorithmManager@@UEAA@XZ */
  local_48 = 0xfffffffffffffffe;
  local_20 = DAT_18003c000 ^ (ulonglong)auStack_78;
  *(undefined ***)this = vftable_for_CAbstractUserModule_;
  *(undefined ***)(this + 0x10) = vftable_for_CModuleSharedMemoryBase_;
  pCVar4 = this + 0x24948;
  lVar6 = 0x104;
  local_58 = this;
  do {
    if (*(void **)pCVar4 != (void *)0x0) {
      operator_delete__(*(void **)pCVar4);
      *(undefined8 *)(pCVar4 + 8) = 0;
    }
    pCVar4 = pCVar4 + 0x10;
    lVar6 = lVar6 + -1;
  } while (lVar6 != 0);
  if (-1 < *(int *)(this + 0x259ac)) {
    FUN_18000c940((ulonglong *)local_40);
    pppuVar8 = local_40;
    if (0xf < local_28) {
      pppuVar8 = (undefined8 ***)local_40[0];
    }
    VM_M_SetBinayData(*(undefined4 *)(this + 0x259ac),"DelRelateProc",pppuVar8,local_30);
    if (0xf < local_28) {
      operator_delete(local_40[0]);
    }
  }
  DeInit(this);
  MonitoringSubFolderDeInit(this);
  if (*(void **)(this + 0x25d50) != (void *)0x0) {
    operator_delete(*(void **)(this + 0x25d50));
    *(undefined8 *)(this + 0x25d50) = 0;
    *(undefined8 *)(this + 0x25d58) = 0;
    *(undefined8 *)(this + 0x25d60) = 0;
  }
  if (*(HANDLE *)(this + 0x25d48) != (HANDLE)0x0) {
    CloseHandle(*(HANDLE *)(this + 0x25d48));
    *(undefined8 *)(this + 0x25d48) = 0;
  }
  if (*(HANDLE *)(this + 0x25d38) != (HANDLE)0x0) {
    CloseHandle(*(HANDLE *)(this + 0x25d38));
    *(undefined8 *)(this + 0x25d38) = 0;
  }
  if (*(HANDLE *)(this + 0x25d20) != (HANDLE)0x0) {
    WaitForSingleObject(*(HANDLE *)(this + 0x25d20),0xffffffff);
    CloseHandle(*(HANDLE *)(this + 0x25d20));
    *(undefined8 *)(this + 0x25d20) = 0;
  }
  FUN_1800261c0((longlong *)(this + 0x25d08),&local_50,(longlong *)**(longlong **)(this + 0x25d08),
                *(longlong **)(this + 0x25d08));
  operator_delete(*(void **)(this + 0x25d08));
  _Mtx_destroy(this + 0x25d00);
  if (*(HANDLE *)(this + 0x25cf0) != (HANDLE)0x0) {
    WaitForSingleObject(*(HANDLE *)(this + 0x25cf0),0xffffffff);
    CloseHandle(*(HANDLE *)(this + 0x25cf0));
    *(undefined8 *)(this + 0x25cf0) = 0;
  }
  DeleteCriticalSection((LPCRITICAL_SECTION)(this + 0x25cc8));
  if (0xf < *(ulonglong *)(this + 0x25cb8)) {
    operator_delete(*(void **)(this + 0x25ca0));
  }
  *(undefined8 *)(this + 0x25cb8) = 0xf;
  *(undefined8 *)(this + 0x25cb0) = 0;
  this[0x25ca0] = (CMyAlgorithmManager)0x0;
  plVar1 = *(longlong **)(this + 0x25c88);
  plVar3 = (longlong *)*plVar1;
  *plVar1 = (longlong)plVar1;
  *(longlong *)(*(longlong *)(this + 0x25c88) + 8) = *(longlong *)(this + 0x25c88);
  *(undefined8 *)(this + 0x25c90) = 0;
  if (plVar3 != *(longlong **)(this + 0x25c88)) {
    do {
      plVar1 = (longlong *)*plVar3;
      operator_delete(plVar3);
      plVar3 = plVar1;
    } while (plVar1 != (longlong *)*(longlong *)(this + 0x25c88));
  }
  operator_delete(*(void **)(this + 0x25c88));
  puVar7 = *(undefined8 **)(this + 0x25af8);
  if (puVar7 != (undefined8 *)0x0) {
    puVar2 = *(undefined8 **)(this + 0x25b00);
    if (puVar7 != puVar2) {
      puVar5 = puVar7 + 7;
      do {
        if (0xf < *puVar5) {
          operator_delete((void *)puVar5[-3]);
        }
        *puVar5 = 0xf;
        puVar5[-1] = 0;
        *(undefined1 *)(puVar5 + -3) = 0;
        if (0xf < puVar5[-4]) {
          operator_delete((void *)*puVar7);
        }
        puVar5[-4] = 0xf;
        puVar5[-5] = 0;
        *(undefined1 *)puVar7 = 0;
        puVar7 = puVar7 + 8;
        puVar5 = puVar5 + 8;
      } while (puVar7 != puVar2);
    }
    operator_delete(*(void **)(this + 0x25af8));
    *(undefined8 *)(this + 0x25af8) = 0;
    *(undefined8 *)(this + 0x25b00) = 0;
    *(undefined8 *)(this + 0x25b08) = 0;
  }
  if (0xf < *(ulonglong *)(this + 0x25aa0)) {
    operator_delete(*(void **)(this + 0x25a88));
  }
  *(undefined8 *)(this + 0x25aa0) = 0xf;
  *(undefined8 *)(this + 0x25a98) = 0;
  this[0x25a88] = (CMyAlgorithmManager)0x0;
  if (0xf < *(ulonglong *)(this + 0x25a80)) {
    operator_delete(*(void **)(this + 0x25a68));
  }
  *(undefined8 *)(this + 0x25a80) = 0xf;
  *(undefined8 *)(this + 0x25a78) = 0;
  this[0x25a68] = (CMyAlgorithmManager)0x0;
  DeleteCriticalSection((LPCRITICAL_SECTION)(this + 0x259b8));
  if (0xf < *(ulonglong *)(this + 0x259a0)) {
    operator_delete(*(void **)(this + 0x25988));
  }
  *(undefined8 *)(this + 0x259a0) = 0xf;
  *(undefined8 *)(this + 0x25998) = 0;
  this[0x25988] = (CMyAlgorithmManager)0x0;
  DeleteCriticalSection((LPCRITICAL_SECTION)(this + 0x24910));
  DeleteCriticalSection((LPCRITICAL_SECTION)(this + 0x248e8));
  *(undefined ***)(this + 0x248c0) = ImitateCircleList::vftable;
  if (*(void **)(this + 0x248d0) != (void *)0x0) {
    operator_delete(*(void **)(this + 0x248d0));
    *(undefined8 *)(this + 0x248d0) = 0;
    *(undefined8 *)(this + 0x248d8) = 0;
    *(undefined8 *)(this + 0x248e0) = 0;
  }
  DeleteCriticalSection((LPCRITICAL_SECTION)(this + 0x24898));
  *(undefined ***)(this + 0x24870) = ImitateCircleList::vftable;
  if (*(void **)(this + 0x24880) != (void *)0x0) {
    operator_delete(*(void **)(this + 0x24880));
    *(undefined8 *)(this + 0x24880) = 0;
    *(undefined8 *)(this + 0x24888) = 0;
    *(undefined8 *)(this + 0x24890) = 0;
  }
  if (0xf < *(ulonglong *)(this + 0x3e0)) {
    operator_delete(*(void **)(this + 0x3c8));
  }
  *(undefined8 *)(this + 0x3e0) = 0xf;
  *(undefined8 *)(this + 0x3d8) = 0;
  this[0x3c8] = (CMyAlgorithmManager)0x0;
  plVar1 = *(longlong **)(this + 0x3b8);
  plVar3 = (longlong *)*plVar1;
  *plVar1 = (longlong)plVar1;
  *(longlong *)(*(longlong *)(this + 0x3b8) + 8) = *(longlong *)(this + 0x3b8);
  *(undefined8 *)(this + 0x3c0) = 0;
  if (plVar3 != *(longlong **)(this + 0x3b8)) {
    do {
      plVar1 = (longlong *)*plVar3;
      if (0xf < (ulonglong)plVar3[5]) {
        operator_delete((void *)plVar3[2]);
      }
      plVar3[5] = 0xf;
      plVar3[4] = 0;
      *(undefined1 *)(plVar3 + 2) = 0;
      operator_delete(plVar3);
      plVar3 = plVar1;
    } while (plVar1 != (longlong *)*(longlong *)(this + 0x3b8));
  }
  operator_delete(*(void **)(this + 0x3b8));
  FUN_180006fe0((longlong *)(this + 0x10));
  CAbstractUserModule::~CAbstractUserModule((CAbstractUserModule *)this);
  return;
}

