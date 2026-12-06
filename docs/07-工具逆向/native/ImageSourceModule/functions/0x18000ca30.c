// rea decompile_all
// name: CMyAlgorithmManager::CMyAlgorithmManager
// address: 0x18000ca30
// body: available
// range: 0x18000ca30-0x18000cf48 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* public: __cdecl CMyAlgorithmManager::CMyAlgorithmManager(void) __ptr64 */

CMyAlgorithmManager * __thiscall CMyAlgorithmManager::CMyAlgorithmManager(CMyAlgorithmManager *this)

{
  CMyAlgorithmManager *pCVar1;
  int iVar2;
  DWORD DVar3;
  undefined8 uVar4;
  CMyAlgorithmManager *pCVar5;
  LPCRITICAL_SECTION lpCriticalSection;
  undefined8 in_R9;
  CMyAlgorithmManager *local_res10;
  
                    /* 0xca30  1  ??0CMyAlgorithmManager@@QEAA@XZ */
  CAbstractUserModule::CAbstractUserModule((CAbstractUserModule *)this);
  pCVar1 = this + 0x10;
  *(undefined ***)pCVar1 = CModuleSharedMemoryBase::vftable;
  *(undefined4 *)(this + 0x18) = 1;
  *(undefined8 *)(this + 0x70) = 0;
  *(undefined8 *)(this + 0x78) = 0;
  local_res10 = pCVar1;
  uVar4 = FUN_1800097b0();
  *(undefined8 *)(this + 0x70) = uVar4;
  *(undefined8 *)(this + 0x80) = 0;
  *(undefined8 *)(this + 0x88) = 0;
  uVar4 = FUN_180009800();
  *(undefined8 *)(this + 0x80) = uVar4;
  pCVar5 = pCVar1;
  FUN_180008400((longlong)pCVar1);
  *(undefined ***)this = vftable_for_CAbstractUserModule_;
  *(undefined ***)pCVar1 = vftable_for_CModuleSharedMemoryBase_;
  *(undefined8 *)(this + 0x3b8) = 0;
  *(undefined8 *)(this + 0x3c0) = 0;
  uVar4 = FUN_180026750(pCVar5,(undefined8 *)0x0,(undefined8 *)0x0);
  *(undefined8 *)(this + 0x3b8) = uVar4;
  *(undefined8 *)(this + 0x3e0) = 0xf;
  *(undefined8 *)(this + 0x3d8) = 0;
  this[0x3c8] = (CMyAlgorithmManager)0x0;
  *(undefined ***)(this + 0x24870) = ImitateCircleList::vftable;
  *(undefined4 *)(this + 0x24878) = 0xffffffff;
  *(undefined8 *)(this + 0x24880) = 0;
  *(undefined8 *)(this + 0x24888) = 0;
  *(undefined8 *)(this + 0x24890) = 0;
  InitializeCriticalSection((LPCRITICAL_SECTION)(this + 0x24898));
  *(undefined ***)(this + 0x248c0) = ImitateCircleList::vftable;
  *(undefined4 *)(this + 0x248c8) = 0xffffffff;
  *(undefined8 *)(this + 0x248d0) = 0;
  *(undefined8 *)(this + 0x248d8) = 0;
  *(undefined8 *)(this + 0x248e0) = 0;
  InitializeCriticalSection((LPCRITICAL_SECTION)(this + 0x248e8));
  InitializeCriticalSection((LPCRITICAL_SECTION)(this + 0x24910));
  *(undefined8 *)(this + 0x259a0) = 0xf;
  *(undefined8 *)(this + 0x25998) = 0;
  this[0x25988] = (CMyAlgorithmManager)0x0;
  *(undefined4 *)(this + 0x259b0) = 0;
  lpCriticalSection = (LPCRITICAL_SECTION)(this + 0x259b8);
  InitializeCriticalSection(lpCriticalSection);
  *(undefined8 *)(this + 0x25a80) = 0xf;
  *(undefined8 *)(this + 0x25a78) = 0;
  this[0x25a68] = (CMyAlgorithmManager)0x0;
  *(undefined8 *)(this + 0x25aa0) = 0xf;
  *(undefined8 *)(this + 0x25a98) = 0;
  this[0x25a88] = (CMyAlgorithmManager)0x0;
  *(undefined8 *)(this + 0x25af8) = 0;
  *(undefined8 *)(this + 0x25b00) = 0;
  *(undefined8 *)(this + 0x25b08) = 0;
  *(undefined8 *)(this + 0x25c88) = 0;
  *(undefined8 *)(this + 0x25c90) = 0;
  uVar4 = FUN_1800267a0(lpCriticalSection,(undefined8 *)0x0,(undefined8 *)0x0);
  *(undefined8 *)(this + 0x25c88) = uVar4;
  *(undefined8 *)(this + 0x25cb8) = 0xf;
  *(undefined8 *)(this + 0x25cb0) = 0;
  this[0x25ca0] = (CMyAlgorithmManager)0x0;
  InitializeCriticalSection((LPCRITICAL_SECTION)(this + 0x25cc8));
  *(undefined8 *)(this + 0x25cf0) = 0;
  iVar2 = _Mtx_init(this + 0x25d00,2);
  if (iVar2 != 0) {
    std::_Throw_C_error(iVar2);
  }
  *(undefined8 *)(this + 0x25d08) = 0;
  *(undefined8 *)(this + 0x25d10) = 0;
  uVar4 = FUN_1800269a0();
  *(undefined8 *)(this + 0x25d08) = uVar4;
  *(undefined8 *)(this + 0x25d20) = 0;
  *(undefined8 *)(this + 0x25d38) = 0;
  *(undefined8 *)(this + 0x25d48) = 0;
  *(undefined8 *)(this + 0x25d50) = 0;
  *(undefined8 *)(this + 0x25d58) = 0;
  *(undefined8 *)(this + 0x25d60) = 0;
  *(undefined8 *)(this + 0x90) = 0;
  *(undefined8 *)(this + 0x98) = 0;
  this[1000] = (CMyAlgorithmManager)0x0;
  FUN_180001aa0((ulonglong *)(this + 0x3c8),&DAT_18002d7f2,0);
  memset(this + 0x3ec,0,0x24484);
  *(undefined4 *)(this + 0x2a4) = 0x4f4e4f4d;
  *(undefined2 *)(this + 0x2a8) = 0x38;
  *(undefined4 *)(this + 0xa4) = 0x65757254;
  this[0xa8] = (CMyAlgorithmManager)0x0;
  *(undefined4 *)(this + 0x1a4) = 0x736c6146;
  *(undefined2 *)(this + 0x1a8) = 0x65;
  *(undefined4 *)(this + 0xa0) = 0;
  *(undefined8 *)(this + 0x3a4) = 0;
  *(undefined4 *)(this + 0x3ac) = 0;
  *(undefined4 *)(this + 0x3b0) = 1;
  DVar3 = GetCurrentProcessId();
  *(DWORD *)(this + 0x3b4) = DVar3;
  memset(this + 0x24948,0,0x1040);
  *(undefined4 *)(this + 0x24938) = 0xffffffff;
  *(undefined4 *)(this + 0x259a8) = 1;
  *(undefined4 *)(this + 0x259ac) = 0xffffffff;
  *(undefined8 *)(this + 0x259e0) = 0;
  *(undefined8 *)(this + 0x259e8) = 0;
  *(undefined8 *)(this + 0x259f0) = 0;
  *(undefined8 *)(this + 0x259f8) = 0;
  *(undefined8 *)(this + 0x25a00) = 0;
  *(undefined8 *)(this + 0x25a08) = 0;
  *(undefined8 *)(this + 0x25a10) = 0;
  *(undefined8 *)(this + 0x25a18) = 0;
  *(undefined8 *)(this + 0x25a20) = 0;
  *(undefined8 *)(this + 0x25a28) = 0;
  *(undefined8 *)(this + 0x25a30) = 0;
  *(undefined8 *)(this + 0x25a38) = 0;
  *(undefined8 *)(this + 0x25a40) = 0;
  *(undefined8 *)(this + 0x25a48) = 0;
  *(undefined8 *)(this + 0x25a50) = 0;
  *(undefined8 *)(this + 0x25a58) = 0;
  *(undefined4 *)(this + 0x25a60) = 0;
  *(undefined2 *)(this + 0x25a64) = 0;
  this[0x25a66] = (CMyAlgorithmManager)0x0;
  *(undefined8 *)(this + 0x25aa8) = 0;
  *(undefined8 *)(this + 0x25ab0) = 0;
  *(undefined8 *)(this + 0x25ab8) = 0;
  *(undefined8 *)(this + 0x25ac0) = 0;
  *(undefined8 *)(this + 0x25ac8) = 0;
  *(undefined4 *)(this + 0x25ad0) = 1;
  *(undefined8 *)(this + 0x25ad8) = 0;
  *(undefined4 *)(this + 0x25ae0) = 0;
  *(undefined8 *)(this + 0x25ae8) = 0;
  *(undefined4 *)(this + 0x25af0) = 0;
  *(undefined8 *)(this + 0x25d28) = 0;
  *(undefined4 *)(this + 0x25d30) = 0;
  this[0x25d34] = (CMyAlgorithmManager)0x1;
  this[0x25d40] = (CMyAlgorithmManager)0x0;
  *(undefined4 *)(this + 0x25b10) = 0x736c6146;
  *(undefined2 *)(this + 0x25b14) = 0x65;
  *(undefined4 *)(this + 0x25c10) = 0x1a4;
  this[0x25c18] = (CMyAlgorithmManager)0x0;
  *(undefined8 *)(this + 0x25c20) = 0;
  *(undefined8 *)(this + 0x25c28) = 0;
  *(undefined8 *)(this + 0x25c30) = 0;
  *(undefined8 *)(this + 0x25c38) = 0;
  *(undefined8 *)(this + 0x25c40) = 0;
  *(undefined8 *)(this + 0x25c48) = 0;
  *(undefined8 *)(this + 0x25c50) = 0;
  *(undefined8 *)(this + 0x25c58) = 0;
  *(undefined8 *)(this + 0x25c60) = 0;
  *(undefined8 *)(this + 0x25c68) = 0;
  *(undefined2 *)(this + 0x25c70) = 0;
  *(undefined8 *)(this + 0x25c78) = 0;
  *(undefined4 *)(this + 0x25d68) = 0;
  *(undefined4 *)(this + 0x25c14) = 1;
  FUN_180007e10((longlong)pCVar1,&local_res10,(undefined4 *)0x0,in_R9);
  sscanf_s((char *)local_res10,"%d",this + 0x25c80);
  this[0x25c84] = (CMyAlgorithmManager)0x1;
  MonitoringSubFolderInit(this);
  *(undefined4 *)(this + 0x25d18) = 0;
  return this;
}

